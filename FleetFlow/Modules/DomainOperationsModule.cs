
using System;
using FleetFlow.Services.Interfaces;

namespace FleetFlow
{
    public class DomainOperationsModule
    {
        private readonly IVehicleService _vehicleService;
        private readonly IBranchService _branchService;
        private readonly ICustomerService _customerService;
        private readonly IRentalService _rentalService;
        private readonly IMaintenanceLogService _maintenanceLogService;

        public DomainOperationsModule(
            IVehicleService vehicleService,
            IBranchService branchService,
            ICustomerService customerService,
            IRentalService rentalService,
            IMaintenanceLogService maintenanceLogService)
        {
            _vehicleService = vehicleService;
            _branchService = branchService;
            _customerService = customerService;
            _rentalService = rentalService;
            _maintenanceLogService = maintenanceLogService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("         DOMAIN OPERATIONS");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Validate Customer License");
                Console.WriteLine("2. Check Rental Overdue Status");
                Console.WriteLine("3. Calculate Rental Late Fee");
                Console.WriteLine("4. Calculate Vehicle Daily Rate");
                Console.WriteLine("5. Transfer Vehicle Between Branches");
                Console.WriteLine("6. Mark Vehicle Unavailable");
                Console.WriteLine("7. Record Vehicle Mileage");
                Console.WriteLine("8. Schedule Maintenance");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ValidateCustomerLicense();
                        break;

                    case "2":
                        CheckRentalOverdueStatus();
                        break;

                    case "3":
                        CalculateRentalLateFee();
                        break;

                    case "4":
                        CalculateVehicleDailyRate();
                        break;

                    case "5":
                        TransferVehicle();
                        break;

                    case "6":
                        MarkVehicleUnavailable();
                        break;

                    case "7":
                        RecordVehicleMileage();
                        break;

                    case "8":
                        ScheduleMaintenance();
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

        private void ValidateCustomerLicense()
        {
            try
            {
                Console.WriteLine("\n===== VALIDATE CUSTOMER LICENSE =====");

                Console.Write("Enter Customer ID: ");

                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }

                bool isValid =
                    _customerService.ValidateCustomerLicense(customerId);

                Console.WriteLine(
                    isValid
                        ? "Customer license is valid."
                        : "Customer license is invalid."
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error validating license: " + ex.Message);
            }
        }

        private void CheckRentalOverdueStatus()
        {
            try
            {
                Console.WriteLine("\n===== CHECK RENTAL OVERDUE STATUS =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                bool isOverdue =
                    _rentalService.IsRentalOverdue(rentalId);

                Console.WriteLine(
                    isOverdue
                        ? "This rental is overdue."
                        : "This rental is not overdue."
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking rental: " + ex.Message);
            }
        }

        private void CalculateRentalLateFee()
        {
            try
            {
                Console.WriteLine("\n===== CALCULATE RENTAL LATE FEE =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                decimal lateFee =
                    _rentalService.CalculateLateFee(rentalId);

                Console.WriteLine("Rental Late Fee: Rs." + lateFee);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calculating late fee: " + ex.Message);
            }
        }

        private void CalculateVehicleDailyRate()
        {
            try
            {
                Console.WriteLine("\n===== CALCULATE VEHICLE DAILY RATE =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                decimal dailyRate =
                    _vehicleService.CalculateDailyRate(vehicleId);

                Console.WriteLine("Vehicle Daily Rate: Rs." + dailyRate);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calculating daily rate: " + ex.Message);
            }
        }

        private void TransferVehicle()
        {
            try
            {
                Console.WriteLine("\n===== TRANSFER VEHICLE =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Console.Write("Enter Destination Branch ID: ");

                if (!int.TryParse(Console.ReadLine(), out int toBranchId))
                {
                    Console.WriteLine("Invalid Branch ID.");
                    return;
                }

                _branchService.TransferVehicle(vehicleId, toBranchId);

                Console.WriteLine("Vehicle transferred successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error transferring vehicle: " + ex.Message);
            }
        }

        private void MarkVehicleUnavailable()
        {
            try
            {
                Console.WriteLine("\n===== MARK VEHICLE UNAVAILABLE =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                _vehicleService.MarkVehicleUnavailable(vehicleId);

                Console.WriteLine("Vehicle marked as unavailable!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating vehicle status: " + ex.Message);
            }
        }

        private void RecordVehicleMileage()
        {
            try
            {
                Console.WriteLine("\n===== RECORD VEHICLE MILEAGE =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Console.Write("Enter New Mileage: ");

                if (!int.TryParse(Console.ReadLine(), out int newMileage))
                {
                    Console.WriteLine("Invalid mileage.");
                    return;
                }

                _vehicleService.RecordVehicleMileage(vehicleId, newMileage);

                Console.WriteLine("Vehicle mileage recorded successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error recording mileage: " + ex.Message);
            }
        }

        private void ScheduleMaintenance()
        {
            try
            {
                Console.WriteLine("\n===== SCHEDULE MAINTENANCE =====");

                Console.Write("Enter Maintenance Log ID: ");

                if (!int.TryParse(Console.ReadLine(), out int maintenanceLogId))
                {
                    Console.WriteLine("Invalid Maintenance Log ID.");
                    return;
                }

                _maintenanceLogService.ScheduleMaintenance(maintenanceLogId);

                Console.WriteLine("Maintenance scheduled successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error scheduling maintenance: " + ex.Message);
            }
        }
    }
}
