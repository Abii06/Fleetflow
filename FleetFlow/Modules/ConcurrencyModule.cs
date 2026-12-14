
using System;
using FleetFlow.Services.Interfaces;
using FleetFlow.Services.Implementation;

namespace FleetFlow
{
    public class ConcurrencyModule
    {
        private readonly IBranchService _branchService;
        private readonly IRentalService _rentalService;
        private readonly IInvoiceService _invoiceService;

        public ConcurrencyModule(
            IBranchService branchService,
            IRentalService rentalService,
            IInvoiceService invoiceService)
        {
            _branchService = branchService;
            _rentalService = rentalService;
            _invoiceService = invoiceService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("     CONCURRENCY DEMONSTRATIONS");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Refresh Fleet Availability");
                Console.WriteLine("2. Scan Overdue Rentals");
                Console.WriteLine("3. Sweep Maintenance");
                Console.WriteLine("4. Load Branch Dashboard");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            RefreshFleetAvailability();
                            break;

                        case "2":
                            ScanOverdueRentals();
                            break;

                        case "3":
                            SweepMaintenance();
                            break;

                        case "4":
                            LoadBranchDashboard();
                            break;

                        case "0":
                            isRunning = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Concurrency operation failed: " + ex.Message);
                }
            }
        }

        private FleetConcurrencyService CreateConcurrencyService()
        {
            var branches = _branchService.GetAllBranches();
            var rentals = _rentalService.GetAllRentals();

            return new FleetConcurrencyService(branches, rentals);
        }

        private void RefreshFleetAvailability()
        {
            Console.WriteLine("\nRefreshing fleet availability...");

            FleetConcurrencyService service = CreateConcurrencyService();

            service.RefreshFleetAvailabilityAsync()
                   .GetAwaiter()
                   .GetResult();

            Console.WriteLine("Fleet availability refresh completed.");
        }

        private void ScanOverdueRentals()
        {
            Console.WriteLine("\nScanning overdue rentals...");

            FleetConcurrencyService service = CreateConcurrencyService();

            service.ScanOverdueRentalsAsync()
                   .GetAwaiter()
                   .GetResult();

            Console.WriteLine("Overdue rental scan completed.");
        }

        private void SweepMaintenance()
        {
            Console.Write("\nEnter mileage threshold: ");

            if (!int.TryParse(Console.ReadLine(), out int mileageThreshold) ||
                mileageThreshold <= 0)
            {
                Console.WriteLine("Please enter a valid positive mileage.");
                return;
            }

            Console.WriteLine("\nSweeping maintenance records...");

            FleetConcurrencyService service = CreateConcurrencyService();

            service.SweepMaintenanceAsync(mileageThreshold)
                   .GetAwaiter()
                   .GetResult();

            Console.WriteLine("Maintenance sweep completed.");
        }

        private void LoadBranchDashboard()
        {
            Console.Write("\nEnter Branch ID: ");

            if (!int.TryParse(Console.ReadLine(), out int branchId) ||
                branchId <= 0)
            {
                Console.WriteLine("Please enter a valid Branch ID.");
                return;
            }

            var invoices = _invoiceService.GetAllInvoices();

            Console.WriteLine("\nLoading branch dashboard...");

            FleetConcurrencyService service = CreateConcurrencyService();

            service.LoadBranchDashboardAsync(branchId, invoices)
                   .GetAwaiter()
                   .GetResult();

            Console.WriteLine("Branch dashboard loading completed.");
        }
    }
}
