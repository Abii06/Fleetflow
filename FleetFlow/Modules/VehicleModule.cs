
using System;
using System.Collections.Generic;
using FleetFlow.Services.Interfaces;
using FleetFlow.Entities;
using System.Linq;

namespace FleetFlow
{
    public class VehicleModule
    {
        private readonly IVehicleService _vehicleService;
        private readonly IBranchService _branchService;

        public VehicleModule(
            IVehicleService vehicleService,
            IBranchService branchService)
        {
            _vehicleService = vehicleService;
            _branchService = branchService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("       VEHICLE MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. View Vehicle By ID");
                Console.WriteLine("3. View All Vehicles");
                Console.WriteLine("4. Update Vehicle");
                Console.WriteLine("5. Delete Vehicle");
                Console.WriteLine("6. Mark Vehicle Unavailable");
                Console.WriteLine("7. Record Vehicle Mileage");
                Console.WriteLine("8. Calculate Daily Rate");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddVehicle();
                        break;

                    case "2":
                        ViewVehicleById();
                        break;

                    case "3":
                        ViewAllVehicles();
                        break;

                    case "4":
                        UpdateVehicle();
                        break;

                    case "5":
                        DeleteVehicle();
                        break;

                    case "6":
                        MarkVehicleUnavailable();
                        break;

                    case "7":
                        RecordVehicleMileage();
                        break;

                    case "8":
                        CalculateVehicleDailyRate();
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


        private void AddVehicle()
        {
            try
            {
                Console.WriteLine("\n===== ADD VEHICLE =====");
                Console.WriteLine("1. Car");
                Console.WriteLine("2. Van");

                Console.Write("Select vehicle type: ");
                string? type = Console.ReadLine();

                if (type != "1" && type != "2")
                {
                    Console.WriteLine("Invalid vehicle type.");
                    return;
                }

                List<Branch> branches = _branchService.GetAllBranches();

                if (branches.Count == 0)
                {
                    Console.WriteLine("No branches found. Add a branch first.");
                    return;
                }

                Console.WriteLine("\n===== AVAILABLE BRANCHES =====");

                foreach (Branch branch in branches)
                {
                    Console.WriteLine(
                        $"Branch ID: {branch.BranchID} | Branch Name: {branch.BranchName}");
                }

                Console.Write("\nEnter Branch ID: ");

                if (!int.TryParse(Console.ReadLine(), out int branchId))
                {
                    Console.WriteLine("Invalid Branch ID.");
                    return;
                }

                Branch? selectedBranch = branches.FirstOrDefault(
                    b => b.BranchID == branchId);

                if (selectedBranch == null)
                {
                    Console.WriteLine("Branch does not exist.");
                    return;
                }

                Console.Write("Enter plate number: ");
                string plateNumber = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(plateNumber))
                {
                    Console.WriteLine("Plate number cannot be empty.");
                    return;
                }

                Console.Write("Enter make: ");
                string make = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(make))
                {
                    Console.WriteLine("Make is required.");
                    return;
                }

                Console.Write("Enter model: ");
                string model = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(model))
                {
                    Console.WriteLine("Model is required.");
                    return;
                }

                Console.Write("Enter mileage: ");

                if (!int.TryParse(Console.ReadLine(), out int mileage) || mileage < 0)
                {
                    Console.WriteLine("Mileage must be a valid non-negative number.");
                    return;
                }

                Console.Write("Enter status: ");
                string status = Console.ReadLine() ?? "Available";

                Vehicle vehicle;

                if (type == "1")
                {
                    Console.Write("Enter seating capacity: ");

                    if (!int.TryParse(Console.ReadLine(), out int capacity) || capacity <= 0)
                    {
                        Console.WriteLine("Seating capacity must be a positive number.");
                        return;
                    }

                    vehicle = new Car(
                        0, plateNumber, mileage, status, capacity);
                    vehicle.Make = make;
                    vehicle.Model = model;

                }
                else
                {
                    Console.Write("Enter cargo volume: ");

                    if (!decimal.TryParse(
    Console.ReadLine(), out decimal cargoVolume) || cargoVolume <= 0)
                    {
                        Console.WriteLine("Cargo volume must be a positive number.");
                        return;
                    }

                    vehicle = new Van(
                        0, plateNumber, mileage, status, cargoVolume);
                    vehicle.Make = make;
                    vehicle.Model = model;
                }
                vehicle.BranchID = selectedBranch.BranchID;

                _vehicleService.AddVehicle(vehicle);

                Console.WriteLine(
                    $"Vehicle added successfully to {selectedBranch.BranchName}!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding vehicle: " + ex.Message);
            }
        }


        private void ViewVehicleById()
        {
            try
            {
                Console.WriteLine("\n===== VIEW VEHICLE =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Vehicle vehicle =
                    _vehicleService.GetVehicleById(vehicleId);

                Console.WriteLine("\n----- VEHICLE DETAILS -----");
                Console.WriteLine("Vehicle ID: " + vehicle.VehicleID);
                Console.WriteLine("Plate Number: " + vehicle.PlateNumber);
                Console.WriteLine("Category: " + vehicle.Category);
                Console.WriteLine("Make: " + vehicle.Make);
                Console.WriteLine("Model: " + vehicle.Model);
                Console.WriteLine("Mileage: " + vehicle.Mileage);
                Console.WriteLine("Branch ID: " + vehicle.BranchID);
                Console.WriteLine("Status: " + vehicle.Status);
                Console.WriteLine(
                    "Daily Rate: Rs." + vehicle.CalculateDailyRate());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving vehicle: " + ex.Message);
            }
        }

        private void ViewAllVehicles()
        {
            try
            {
                Console.WriteLine("\n===== ALL VEHICLES =====");

                List<Vehicle> vehicles =
                    _vehicleService.GetAllVehicles();

                if (vehicles.Count == 0)
                {
                    Console.WriteLine("No vehicles found.");
                    return;
                }

                foreach (Vehicle vehicle in vehicles)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Vehicle ID: " + vehicle.VehicleID);
                    Console.WriteLine("Plate Number: " + vehicle.PlateNumber);
                    Console.WriteLine("Category: " + vehicle.Category);
                    Console.WriteLine("Make: " + vehicle.Make);
                    Console.WriteLine("Model: " + vehicle.Model);
                    Console.WriteLine("Mileage: " + vehicle.Mileage);
                    Console.WriteLine("Branch ID: " + vehicle.BranchID);
                    Console.WriteLine("Status: " + vehicle.Status);
                    Console.WriteLine(
                        "Daily Rate: Rs." + vehicle.CalculateDailyRate());
                }

                Console.WriteLine("\nTotal Vehicles: " + vehicles.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving vehicles: " + ex.Message);
            }
        }

        private void UpdateVehicle()
        {
            try
            {
                Console.WriteLine("\n===== UPDATE VEHICLE =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Vehicle vehicle =
                    _vehicleService.GetVehicleById(vehicleId);

                Console.WriteLine("\nCurrent Vehicle Details:");
                Console.WriteLine("Plate Number: " + vehicle.PlateNumber);
                Console.WriteLine("Make: " + vehicle.Make);
                Console.WriteLine("Model: " + vehicle.Model);
                Console.WriteLine("Mileage: " + vehicle.Mileage);
                Console.WriteLine("Status: " + vehicle.Status);

                Console.Write("\nEnter new plate number: ");
                vehicle.PlateNumber = Console.ReadLine() ?? "";

                Console.Write("Enter new make: ");
                vehicle.Make = Console.ReadLine() ?? "";

                Console.Write("Enter new model: ");
                vehicle.Model = Console.ReadLine() ?? "";

                Console.Write("Enter new mileage: ");

                if (!int.TryParse(Console.ReadLine(), out int mileage))
                {
                    Console.WriteLine("Invalid mileage.");
                    return;
                }

                vehicle.Mileage = mileage;

                Console.Write("Enter new status: ");
                vehicle.Status = Console.ReadLine() ?? "";

                _vehicleService.UpdateVehicle(vehicle);

                Console.WriteLine("Vehicle updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating vehicle: " + ex.Message);
            }
        }

        private void DeleteVehicle()
        {
            try
            {
                Console.WriteLine("\n===== DELETE VEHICLE =====");

                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Vehicle vehicle =
                    _vehicleService.GetVehicleById(vehicleId);

                Console.WriteLine("\nVehicle to be deleted:");
                Console.WriteLine("Plate Number: " + vehicle.PlateNumber);
                Console.WriteLine("Category: " + vehicle.Category);

                Console.Write("Confirm deletion? (Y/N): ");
                string? confirmation = Console.ReadLine();

                if (confirmation?.ToUpper() == "Y")
                {
                    _vehicleService.DeleteVehicle(vehicleId);
                    Console.WriteLine("Vehicle deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Vehicle deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting vehicle: " + ex.Message);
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

                Console.WriteLine(
                    "Vehicle marked as unavailable successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error updating vehicle status: " + ex.Message);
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

                Console.Write("Enter new mileage: ");

                if (!int.TryParse(Console.ReadLine(), out int newMileage))
                {
                    Console.WriteLine("Invalid mileage.");
                    return;
                }

                _vehicleService.RecordVehicleMileage(
                    vehicleId, newMileage);

                Console.WriteLine(
                    "Vehicle mileage updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error recording mileage: " + ex.Message);
            }
        }

        private void CalculateVehicleDailyRate()
        {
            try
            {
                Console.WriteLine("\n===== CALCULATE DAILY RATE =====");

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
                Console.WriteLine(
                    "Error calculating daily rate: " + ex.Message);
            }
        }
    }
}
