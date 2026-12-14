
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FleetFlow.Entities;
using System.Collections.Concurrent;
using System.Threading;

namespace FleetFlow.Services.Implementation
{
    public class FleetConcurrencyService
    {
        private readonly List<Branch> _branches;
        private readonly List<Rental> _rentals;
        public ConcurrentQueue<Invoice> LateFeeInvoiceQueue { get; }
    = new ConcurrentQueue<Invoice>();

        public FleetConcurrencyService(
    List<Branch> branches,
    List<Rental> rentals)
        {
            ArgumentNullException.ThrowIfNull(branches);
            ArgumentNullException.ThrowIfNull(rentals);

            _branches = branches.ToList();
            _rentals = rentals.ToList();
        }
        // Scenario 1: Parallel fleet availability refresh
        public async Task RefreshFleetAvailabilityAsync()
        {
            DateTime beforeTime = DateTime.Now;

            Console.WriteLine(
                $"Fleet refresh started: {beforeTime}");

            Task[] branchTasks = _branches.Select(branch =>
                Task.Run(() =>
                {
                    foreach (Vehicle vehicle in branch.Fleet)
                    {
                        bool hasOpenRental = _rentals.Any(r =>
                            r.Vehicle.VehicleID == vehicle.VehicleID &&
                            !r.ActualReturnDate.HasValue);

                        if (hasOpenRental)
                        {
                            vehicle.MarkUnavailable();
                        }
                        else if (vehicle.Status != "Maintenance")
                        {
                            vehicle.Status = "Available";
                        }
                    }

                    Console.WriteLine(
                        $"Branch {branch.BranchID} refreshed.");
                })
            ).ToArray();

            await Task.WhenAll(branchTasks);

            DateTime afterTime = DateTime.Now;

            Console.WriteLine(
                $"Fleet refresh completed: {afterTime}");

        }

        public async Task ScanOverdueRentalsAsync()
        {
            int nextInvoiceId = 0;

            var branchGroups = _rentals
                .Where(r => r.Vehicle != null)
                .GroupBy(r => r.Vehicle.BranchID);

            Task[] branchTasks = branchGroups.Select(group =>
                Task.Run(() =>
                {
                    foreach (Rental rental in group)
                    {
                        if (!rental.ActualReturnDate.HasValue &&
                            rental.ExpectedReturnDate < DateOnly.FromDateTime(DateTime.Today))
                        {
                            decimal lateFee = rental.CalculateLateFee();

                            int invoiceId = Interlocked.Increment(
                                ref nextInvoiceId);

                            Invoice invoice = new Invoice(
                                invoiceId,
                                rental,
                                0m,
                                lateFee,
                                DateOnly.FromDateTime(DateTime.Today));

                            LateFeeInvoiceQueue.Enqueue(invoice);

                            Console.WriteLine(
                                $"Overdue rental {rental.RentalID} detected. " +
                                $"Late fee: Rs.{lateFee}");
                        }
                    }

                    Console.WriteLine(
                        $"Branch {group.Key} overdue scan completed.");
                })
            ).ToArray();

            await Task.WhenAll(branchTasks);

            Console.WriteLine(
                $"Total late-fee invoices queued: {LateFeeInvoiceQueue.Count}");
        }


        public async Task SweepMaintenanceAsync(int mileageThreshold)
        {
            if (mileageThreshold < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(mileageThreshold));

            var allVehicles = _branches
                .SelectMany(branch => branch.Fleet)
                .ToList();

            await Parallel.ForEachAsync(
                allVehicles,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = Environment.ProcessorCount
                },
                (vehicle, cancellationToken) =>
                {
                    int mileageSinceService =
                        vehicle.Mileage - vehicle.LastServiceMileage;

                    if (mileageSinceService >= mileageThreshold)
                    {
                        Console.WriteLine(
                            $"Vehicle {vehicle.VehicleID} is due for maintenance.");
                    }
                    else if (mileageSinceService >= mileageThreshold * 0.8)
                    {
                        Console.WriteLine(
                            $"Vehicle {vehicle.VehicleID} is approaching maintenance.");
                    }

                    return ValueTask.CompletedTask;
                });

            Console.WriteLine("Maintenance sweep completed.");
        }


        public async Task LoadBranchDashboardAsync(
            int branchId,
            List<Invoice> invoices)
        {
            ArgumentNullException.ThrowIfNull(invoices);
            Branch? branch = _branches.FirstOrDefault(
                b => b.BranchID == branchId);

            if (branch == null)
                throw new KeyNotFoundException(
                    $"Branch {branchId} was not found.");

            Task<int> availableVehiclesTask = Task.Run(() =>
                branch.GetAvailableVehicles().Count);

            Task<int> activeRentalsTask = Task.Run(() =>
                _rentals.Count(r =>
                    r.Vehicle.BranchID == branchId &&
                    !r.ActualReturnDate.HasValue));

            Task<int> overdueRentalsTask = Task.Run(() =>
                _rentals.Count(r =>
                    r.Vehicle.BranchID == branchId &&
                    !r.ActualReturnDate.HasValue &&
                    r.ExpectedReturnDate < DateOnly.FromDateTime(DateTime.Today)));

            Task<decimal> revenueTask = Task.Run(() =>
                invoices
                    .Where(i =>
                        i.Rental.Vehicle.BranchID == branchId)
                    .Sum(i => i.TotalAmount + i.LateFee));

            await Task.WhenAll(
                availableVehiclesTask,
                activeRentalsTask,
                overdueRentalsTask,
                revenueTask);

            Console.WriteLine($"\n===== Branch {branchId} Dashboard =====");
            Console.WriteLine(
                $"Available Vehicles: {await availableVehiclesTask}");
            Console.WriteLine(
                $"Active Rentals: {await activeRentalsTask}");
            Console.WriteLine(
                $"Overdue Rentals: {await overdueRentalsTask}");
            Console.WriteLine(
                $"Total Revenue: Rs.{await revenueTask}");
        }

    }
}
