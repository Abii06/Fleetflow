
using System;
using System.Collections.Generic;
using FleetFlow.Services.Interfaces;
using FleetFlow.Entities;
using FleetFlow.Reports;

namespace FleetFlow
{
    public class ReportModule
    {
        private readonly IVehicleService _vehicleService;
        private readonly IRentalService _rentalService;
        private readonly IInvoiceService _invoiceService;
        private readonly ReportGenerator _reportGenerator;

        public ReportModule(
            IVehicleService vehicleService,
            IRentalService rentalService,
            IInvoiceService invoiceService,
            ReportGenerator reportGenerator)
        {
            _vehicleService = vehicleService;
            _rentalService = rentalService;
            _invoiceService = invoiceService;
            _reportGenerator = reportGenerator;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("           REPORTS");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Most Rented Vehicles");
                Console.WriteLine("2. Overdue Rentals");
                Console.WriteLine("3. Monthly Revenue By Branch");
                Console.WriteLine("4. Average Rental Duration By Category");
                Console.WriteLine("5. Vehicles Due For Maintenance");
                Console.WriteLine("6. Top Spending Customers");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        MostRentedVehicles();
                        break;

                    case "2":
                        OverdueRentals();
                        break;

                    case "3":
                        MonthlyRevenueByBranch();
                        break;

                    case "4":
                        AverageRentalDurationByCategory();
                        break;

                    case "5":
                        VehiclesDueForMaintenance();
                        break;

                    case "6":
                        TopSpendingCustomers();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void MostRentedVehicles()
        {
            try
            {
                Console.WriteLine("\n===== MOST RENTED VEHICLES =====");

                Console.Write("Enter number of vehicles to display: ");

                if (!int.TryParse(Console.ReadLine(), out int topN) || topN <= 0)
                {
                    Console.WriteLine("Enter a valid positive number.");
                    return;
                }

                List<Rental> rentals = _rentalService.GetAllRentals();

                List<Vehicle> vehicles =
                    _reportGenerator.GetMostRentedVehicles(rentals, topN);

                if (vehicles.Count == 0)
                {
                    Console.WriteLine("No rental data available.");
                    return;
                }

                int rank = 1;

                foreach (Vehicle vehicle in vehicles)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Rank: " + rank++);
                    Console.WriteLine("Vehicle ID: " + vehicle.VehicleID);
                    Console.WriteLine("Plate Number: " + vehicle.PlateNumber);
                    Console.WriteLine("Category: " + vehicle.Category);
                    Console.WriteLine("Make: " + vehicle.Make);
                    Console.WriteLine("Model: " + vehicle.Model);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating report: " + ex.Message);
            }
        }

        private void OverdueRentals()
        {
            try
            {
                Console.WriteLine("\n===== OVERDUE RENTALS =====");

                List<Rental> rentals = _rentalService.GetAllRentals();

                List<Rental> overdueRentals =
                    _reportGenerator.GetOverdueRentals(rentals);

                if (overdueRentals.Count == 0)
                {
                    Console.WriteLine("No overdue rentals found.");
                    return;
                }

                foreach (Rental rental in overdueRentals)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Rental ID: " + rental.RentalID);
                    Console.WriteLine("Vehicle ID: " + rental.Vehicle.VehicleID);
                    Console.WriteLine("Vehicle Plate: " + rental.Vehicle.PlateNumber);
                    Console.WriteLine("Customer ID: " + rental.Customer.CustomerID);
                    Console.WriteLine("Customer Name: " +
                        rental.Customer.FirstName + " " +
                        rental.Customer.LastName);
                    Console.WriteLine("Expected Return Date: " +
                        rental.ExpectedReturnDate);
                    Console.WriteLine("Late Fee: Rs." +
                        rental.CalculateLateFee());
                }

                Console.WriteLine("\nTotal Overdue Rentals: " + overdueRentals.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating report: " + ex.Message);
            }
        }

        private void MonthlyRevenueByBranch()
        {
            try
            {
                Console.WriteLine("\n===== MONTHLY REVENUE BY BRANCH =====");

                List<Invoice> invoices = _invoiceService.GetAllInvoices();

                var revenue =
                    _reportGenerator.GetMonthlyRevenueByBranch(invoices);

                if (revenue.Count == 0)
                {
                    Console.WriteLine("No invoice data available.");
                    return;
                }

                foreach (var item in revenue)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Branch ID: " +
                        (item.Key.BranchID?.ToString() ?? "Not Assigned"));
                    Console.WriteLine("Year: " + item.Key.Year);
                    Console.WriteLine("Month: " + item.Key.Month);
                    Console.WriteLine("Total Revenue: Rs." + item.Value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating report: " + ex.Message);
            }
        }

        private void AverageRentalDurationByCategory()
        {
            try
            {
                Console.WriteLine("\n===== AVERAGE RENTAL DURATION BY CATEGORY =====");

                List<Rental> rentals = _rentalService.GetAllRentals();

                var duration =
                    _reportGenerator.GetAverageRentalDurationByCategory(rentals);

                if (duration.Count == 0)
                {
                    Console.WriteLine("No rental data available.");
                    return;
                }

                foreach (var item in duration)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Vehicle Category: " + item.Key);
                    Console.WriteLine(
                        "Average Rental Duration: " +
                        item.Value.ToString("F2") + " days");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating report: " + ex.Message);
            }
        }

        private void VehiclesDueForMaintenance()
        {
            try
            {
                Console.WriteLine("\n===== VEHICLES DUE FOR MAINTENANCE =====");

                Console.Write("Enter mileage threshold: ");

                if (!int.TryParse(Console.ReadLine(), out int mileageThreshold) ||
                    mileageThreshold < 0)
                {
                    Console.WriteLine("Enter a valid non-negative mileage.");
                    return;
                }

                List<Vehicle> fleet = _vehicleService.GetAllVehicles();

                List<Vehicle> vehicles =
                    _reportGenerator.GetVehiclesDueForMaintenance(
                        fleet,
                        mileageThreshold
                    );

                if (vehicles.Count == 0)
                {
                    Console.WriteLine("No vehicles due for maintenance.");
                    return;
                }

                foreach (Vehicle vehicle in vehicles)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Vehicle ID: " + vehicle.VehicleID);
                    Console.WriteLine("Plate Number: " + vehicle.PlateNumber);
                    Console.WriteLine("Category: " + vehicle.Category);
                    Console.WriteLine("Mileage: " + vehicle.Mileage);
                    Console.WriteLine("Last Service Mileage: " +
                        vehicle.LastServiceMileage);
                }

                Console.WriteLine("\nTotal Vehicles: " + vehicles.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating report: " + ex.Message);
            }
        }

        private void TopSpendingCustomers()
        {
            try
            {
                Console.WriteLine("\n===== TOP SPENDING CUSTOMERS =====");

                Console.Write("Enter number of customers to display: ");

                if (!int.TryParse(Console.ReadLine(), out int topN) || topN <= 0)
                {
                    Console.WriteLine("Enter a valid positive number.");
                    return;
                }

                List<Invoice> invoices = _invoiceService.GetAllInvoices();

                var customers =
                    _reportGenerator.GetTopSpendingCustomers(invoices, topN);

                if (customers.Count == 0)
                {
                    Console.WriteLine("No customer spending data available.");
                    return;
                }

                int rank = 1;

                foreach (var item in customers)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Rank: " + rank++);
                    Console.WriteLine("Customer ID: " + item.Customer.CustomerID);
                    Console.WriteLine("Customer Name: " +
                        item.Customer.FirstName + " " +
                        item.Customer.LastName);
                    Console.WriteLine("Total Spent: Rs." + item.TotalSpent);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating report: " + ex.Message);
            }
        }
    }
}
