
using System.Collections.Generic;
using System.Linq;
using FleetFlow.Entities;

namespace FleetFlow.Reports
{
    public class ReportGenerator
    {
        public List<Vehicle> GetMostRentedVehicles(
            List<Rental> rentals, int topN)
        {
            if (rentals == null || rentals.Count == 0 || topN <= 0)
                return new List<Vehicle>();

            return rentals
                .Where(r => r.Vehicle != null)
                .GroupBy(r => r.Vehicle.VehicleID)
                .OrderByDescending(group => group.Count())
                .Take(topN)
                .Select(group => group.First().Vehicle)
                .ToList();
        }

        public List<Rental> GetOverdueRentals(List<Rental> rentals)
        {
            if (rentals == null || rentals.Count == 0)
                return new List<Rental>();

            return rentals
                .Where(r => !r.ActualReturnDate.HasValue &&
            r.ExpectedReturnDate < DateOnly.FromDateTime(DateTime.Today))
                .ToList();
        }

        public Dictionary<(int? BranchID, int Year, int Month), decimal>
            GetMonthlyRevenueByBranch(List<Invoice> invoices)
        {
            if (invoices == null || invoices.Count == 0)
                return new Dictionary<(int?, int, int), decimal>();

            return invoices
                .Where(i => i.Rental != null && i.Rental.Vehicle != null)
                .GroupBy(i => (
                    BranchID: i.Rental.Vehicle.BranchID,
                    Year: i.IssuedDate.Year,
                    Month: i.IssuedDate.Month
                ))
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(i => i.TotalAmount)
                );
        }

        public Dictionary<string, double> GetAverageRentalDurationByCategory(
            List<Rental> rentals)
        {
            if (rentals == null || rentals.Count == 0)
                return new Dictionary<string, double>();

            return rentals
                .Where(r => r.Vehicle != null)
                .GroupBy(r => r.Vehicle.GetType().Name)
                .ToDictionary(
                    group => group.Key,
                    group => group.Average(r =>
                    {
                        DateOnly endDate = r.ActualReturnDate ?? DateOnly.FromDateTime(DateTime.Today);
                        return (endDate.DayNumber - r.StartDate.DayNumber);
                    })
                );
        }

        public List<Vehicle> GetVehiclesDueForMaintenance(
            List<Vehicle> fleet, int mileageThreshold)
        {
            if (fleet == null || fleet.Count == 0 || mileageThreshold < 0)
                return new List<Vehicle>();

            return fleet
                .Where(v => v.Mileage - v.LastServiceMileage > mileageThreshold)
                .ToList();
        }

        public List<(Customer Customer, decimal TotalSpent)> GetTopSpendingCustomers(
            List<Invoice> invoices, int topN)
        {
            if (invoices == null || invoices.Count == 0 || topN <= 0)
                return new List<(Customer, decimal)>();

            return invoices
                .Where(i => i.Rental != null && i.Rental.Customer != null)
                .GroupBy(i => i.Rental.Customer.CustomerID)
                .Select(group => (
                    Customer: group.First().Rental.Customer,
                    TotalSpent: group.Sum(i => i.TotalAmount)
                ))
                .OrderByDescending(x => x.TotalSpent)
                .Take(topN)
                .ToList();
        }

    }
}
