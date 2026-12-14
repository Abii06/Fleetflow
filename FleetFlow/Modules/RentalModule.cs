
using System;
using System.Collections.Generic;
using FleetFlow.Services.Interfaces;
using FleetFlow.Entities;

namespace FleetFlow
{
    public class RentalModule
    {
        private readonly IRentalService _rentalService;
        private readonly IVehicleService _vehicleService;
        private readonly ICustomerService _customerService;

        public RentalModule(
            IRentalService rentalService,
            IVehicleService vehicleService,
            ICustomerService customerService)
        {
            _rentalService = rentalService;
            _vehicleService = vehicleService;
            _customerService = customerService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("         RENTAL MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add Rental");
                Console.WriteLine("2. View Rental By ID");
                Console.WriteLine("3. View All Rentals");
                Console.WriteLine("4. Update Rental");
                Console.WriteLine("5. Delete Rental");
                Console.WriteLine("6. Close Rental");
                Console.WriteLine("7. Check Overdue Rental");
                Console.WriteLine("8. Calculate Late Fee");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddRental();
                        break;

                    case "2":
                        ViewRentalById();
                        break;

                    case "3":
                        ViewAllRentals();
                        break;

                    case "4":
                        UpdateRental();
                        break;

                    case "5":
                        DeleteRental();
                        break;

                    case "6":
                        CloseRental();
                        break;

                    case "7":
                        CheckOverdueRental();
                        break;

                    case "8":
                        CalculateLateFee();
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

        private void AddRental()
        {
            try
            {
                Console.WriteLine("\n===== ADD RENTAL =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Console.Write("Enter Customer ID: ");

                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }

                Vehicle vehicle = _vehicleService.GetVehicleById(vehicleId);
                Customer customer = _customerService.GetCustomerById(customerId);

                Console.Write("Enter Start Date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly startDate))
                {
                    Console.WriteLine("Invalid start date.");
                    return;
                }

                Console.Write("Enter Expected Return Date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly expectedReturnDate))
                {
                    Console.WriteLine("Invalid expected return date.");
                    return;
                }

                if (expectedReturnDate <= startDate)
                {
                    Console.WriteLine("Expected return date must be after start date.");
                    return;
                }

                Rental rental = new Rental(
                    0,
                    vehicle,
                    customer,
                    startDate,
                    expectedReturnDate
                );

                rental.DailyRate = _vehicleService.CalculateDailyRate(vehicleId);

                _rentalService.AddRental(rental);

                Console.WriteLine("Rental added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding rental: " + ex.Message);
            }
        }

        private void ViewRentalById()
        {
            try
            {
                Console.WriteLine("\n===== VIEW RENTAL =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                Rental rental = _rentalService.GetRentalById(rentalId);

                DisplayRental(rental);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving rental: " + ex.Message);
            }
        }

        private void ViewAllRentals()
        {
            try
            {
                Console.WriteLine("\n===== ALL RENTALS =====");

                List<Rental> rentals = _rentalService.GetAllRentals();

                if (rentals.Count == 0)
                {
                    Console.WriteLine("No rentals found.");
                    return;
                }

                foreach (Rental rental in rentals)
                {
                    DisplayRental(rental);
                }

                Console.WriteLine("\nTotal Rentals: " + rentals.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving rentals: " + ex.Message);
            }
        }

        private void UpdateRental()
        {
            try
            {
                Console.WriteLine("\n===== UPDATE RENTAL =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                Rental rental = _rentalService.GetRentalById(rentalId);

                Console.WriteLine("\nCurrent Rental Details:");
                DisplayRental(rental);

                if (rental.ActualReturnDate.HasValue)
                {
                    Console.WriteLine("A closed rental cannot be updated.");
                    return;
                }

                Console.Write("Enter new Start Date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly startDate))
                {
                    Console.WriteLine("Invalid start date.");
                    return;
                }

                Console.Write("Enter new Expected Return Date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly expectedReturnDate))
                {
                    Console.WriteLine("Invalid expected return date.");
                    return;
                }

                if (expectedReturnDate <= startDate)
                {
                    Console.WriteLine("Expected return date must be after start date.");
                    return;
                }

                rental.StartDate = startDate;
                rental.ExpectedReturnDate = expectedReturnDate;

                _rentalService.UpdateRental(rental);

                Console.WriteLine("Rental updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating rental: " + ex.Message);
            }
        }

        private void DeleteRental()
        {
            try
            {
                Console.WriteLine("\n===== DELETE RENTAL =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                Rental rental = _rentalService.GetRentalById(rentalId);

                Console.WriteLine("\nRental to be deleted:");
                DisplayRental(rental);

                Console.Write("Confirm deletion? (Y/N): ");
                string? confirmation = Console.ReadLine();

                if (confirmation?.ToUpper() == "Y")
                {
                    _rentalService.DeleteRental(rentalId);

                    Console.WriteLine("Rental deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Rental deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting rental: " + ex.Message);
            }
        }

        private void CloseRental()
        {
            try
            {
                Console.WriteLine("\n===== CLOSE RENTAL =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                Console.Write("Enter Actual Return Date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly returnDate))
                {
                    Console.WriteLine("Invalid return date.");
                    return;
                }

                _rentalService.CloseRental(rentalId, returnDate);

                Console.WriteLine("Rental closed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error closing rental: " + ex.Message);
            }
        }

        private void CheckOverdueRental()
        {
            try
            {
                Console.WriteLine("\n===== CHECK OVERDUE RENTAL =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                bool isOverdue = _rentalService.IsRentalOverdue(rentalId);

                if (isOverdue)
                {
                    Console.WriteLine("This rental is overdue.");
                }
                else
                {
                    Console.WriteLine("This rental is not overdue.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking rental: " + ex.Message);
            }
        }

        private void CalculateLateFee()
        {
            try
            {
                Console.WriteLine("\n===== CALCULATE LATE FEE =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                decimal lateFee = _rentalService.CalculateLateFee(rentalId);

                Console.WriteLine("Late Fee: Rs." + lateFee);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calculating late fee: " + ex.Message);
            }
        }

        private void DisplayRental(Rental rental)
        {
            Console.WriteLine("\n----------------------------");
            Console.WriteLine("Rental ID: " + rental.RentalID);
            Console.WriteLine("Vehicle ID: " + rental.Vehicle.VehicleID);
            Console.WriteLine("Vehicle Plate: " + rental.Vehicle.PlateNumber);
            Console.WriteLine("Customer ID: " + rental.Customer.CustomerID);
            Console.WriteLine("Customer Name: " +
                rental.Customer.FirstName + " " +
                rental.Customer.LastName);
            Console.WriteLine("Start Date: " + rental.StartDate);
            Console.WriteLine("Expected Return Date: " + rental.ExpectedReturnDate);
            Console.WriteLine("Actual Return Date: " +
                (rental.ActualReturnDate?.ToString() ?? "Not returned"));
            Console.WriteLine("Daily Rate: Rs." + rental.DailyRate);
            Console.WriteLine("----------------------------");
        }
    }
}
