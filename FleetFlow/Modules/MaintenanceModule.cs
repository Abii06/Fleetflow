
using System;
using System.Collections.Generic;
using FleetFlow.Services.Interfaces;
using FleetFlow.Entities;

namespace FleetFlow
{
    public class MaintenanceModule
    {
        private readonly IMaintenanceLogService _maintenanceLogService;
        private readonly IVehicleService _vehicleService;

        public MaintenanceModule(
            IMaintenanceLogService maintenanceLogService,
            IVehicleService vehicleService)
        {
            _maintenanceLogService = maintenanceLogService;
            _vehicleService = vehicleService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("       MAINTENANCE MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add Maintenance Log");
                Console.WriteLine("2. View Maintenance Log By ID");
                Console.WriteLine("3. View All Maintenance Logs");
                Console.WriteLine("4. Update Maintenance Log");
                Console.WriteLine("5. Delete Maintenance Log");
                Console.WriteLine("6. Schedule Maintenance");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddMaintenanceLog();
                        break;

                    case "2":
                        ViewMaintenanceLogById();
                        break;

                    case "3":
                        ViewAllMaintenanceLogs();
                        break;

                    case "4":
                        UpdateMaintenanceLog();
                        break;

                    case "5":
                        DeleteMaintenanceLog();
                        break;

                    case "6":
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

        private void AddMaintenanceLog()
        {
            try
            {
                Console.WriteLine("\n===== ADD MAINTENANCE LOG =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Vehicle vehicle = _vehicleService.GetVehicleById(vehicleId);

                Console.Write("Enter Service Date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly serviceDate))
                {
                    Console.WriteLine("Invalid service date.");
                    return;
                }

                Console.Write("Enter maintenance description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Enter maintenance cost: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal cost) || cost < 0)
                {
                    Console.WriteLine("Maintenance cost must be a non-negative number.");
                    return;
                }

                MaintenanceLog maintenanceLog = new MaintenanceLog(
                    0,
                    vehicle,
                    serviceDate,
                    description,
                    cost
                );

                _maintenanceLogService.AddMaintenanceLog(maintenanceLog);

                Console.WriteLine("Maintenance log added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding maintenance log: " + ex.Message);
            }
        }

        private void ViewMaintenanceLogById()
        {
            try
            {
                Console.WriteLine("\n===== VIEW MAINTENANCE LOG =====");

                Console.Write("Enter Maintenance Log ID: ");

                if (!int.TryParse(Console.ReadLine(), out int maintenanceLogId))
                {
                    Console.WriteLine("Invalid Maintenance Log ID.");
                    return;
                }

                MaintenanceLog maintenanceLog =
                    _maintenanceLogService.GetMaintenanceLogById(maintenanceLogId);

                DisplayMaintenanceLog(maintenanceLog);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving maintenance log: " + ex.Message);
            }
        }

        private void ViewAllMaintenanceLogs()
        {
            try
            {
                Console.WriteLine("\n===== ALL MAINTENANCE LOGS =====");

                List<MaintenanceLog> maintenanceLogs =
                    _maintenanceLogService.GetAllMaintenanceLogs();

                if (maintenanceLogs.Count == 0)
                {
                    Console.WriteLine("No maintenance logs found.");
                    return;
                }

                foreach (MaintenanceLog maintenanceLog in maintenanceLogs)
                {
                    DisplayMaintenanceLog(maintenanceLog);
                }

                Console.WriteLine("\nTotal Maintenance Logs: " + maintenanceLogs.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving maintenance logs: " + ex.Message);
            }
        }

        private void UpdateMaintenanceLog()
        {
            try
            {
                Console.WriteLine("\n===== UPDATE MAINTENANCE LOG =====");

                Console.Write("Enter Maintenance Log ID: ");

                if (!int.TryParse(Console.ReadLine(), out int maintenanceLogId))
                {
                    Console.WriteLine("Invalid Maintenance Log ID.");
                    return;
                }

                MaintenanceLog maintenanceLog =
                    _maintenanceLogService.GetMaintenanceLogById(maintenanceLogId);

                Console.WriteLine("\nCurrent Maintenance Details:");
                DisplayMaintenanceLog(maintenanceLog);

                Console.Write("Enter new Service Date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly serviceDate))
                {
                    Console.WriteLine("Invalid service date.");
                    return;
                }

                Console.Write("Enter new description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Enter new maintenance cost: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal cost))
                {
                    Console.WriteLine("Invalid maintenance cost.");
                    return;
                }

                maintenanceLog.ServiceDate = serviceDate;
                maintenanceLog.Description = description;
                maintenanceLog.Cost = cost;

                _maintenanceLogService.UpdateMaintenanceLog(maintenanceLog);

                Console.WriteLine("Maintenance log updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating maintenance log: " + ex.Message);
            }
        }

        private void DeleteMaintenanceLog()
        {
            try
            {
                Console.WriteLine("\n===== DELETE MAINTENANCE LOG =====");

                Console.Write("Enter Maintenance Log ID: ");

                if (!int.TryParse(Console.ReadLine(), out int maintenanceLogId))
                {
                    Console.WriteLine("Invalid Maintenance Log ID.");
                    return;
                }

                MaintenanceLog maintenanceLog =
                    _maintenanceLogService.GetMaintenanceLogById(maintenanceLogId);

                Console.WriteLine("\nMaintenance Log to be deleted:");
                DisplayMaintenanceLog(maintenanceLog);

                Console.Write("Confirm deletion? (Y/N): ");
                string? confirmation = Console.ReadLine();

                if (confirmation?.ToUpper() == "Y")
                {
                    _maintenanceLogService.DeleteMaintenanceLog(maintenanceLogId);

                    Console.WriteLine("Maintenance log deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Maintenance log deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting maintenance log: " + ex.Message);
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

        private void DisplayMaintenanceLog(MaintenanceLog maintenanceLog)
        {
            Console.WriteLine("\n----------------------------");
            Console.WriteLine("Maintenance Log ID: " + maintenanceLog.LogID);
            Console.WriteLine("Vehicle ID: " + maintenanceLog.Vehicle.VehicleID);
            Console.WriteLine("Vehicle Plate: " + maintenanceLog.Vehicle.PlateNumber);
            Console.WriteLine("Service Date: " + maintenanceLog.ServiceDate);
            Console.WriteLine("Description: " + maintenanceLog.Description);
            Console.WriteLine("Cost: Rs." + maintenanceLog.Cost);
            Console.WriteLine("Scheduled: " + maintenanceLog.IsScheduled);
            Console.WriteLine("----------------------------");
        }
    }
}
