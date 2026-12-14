
using System;
using System.Collections.Generic;
using FleetFlow.Services.Interfaces;
using FleetFlow.Entities;

namespace FleetFlow
{
    public class BranchModule
    {
        private readonly IBranchService _branchService;

        public BranchModule(IBranchService branchService)
        {
            _branchService = branchService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("        BRANCH MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add Branch");
                Console.WriteLine("2. View Branch By ID");
                Console.WriteLine("3. View All Branches");
                Console.WriteLine("4. Update Branch");
                Console.WriteLine("5. Delete Branch");
                Console.WriteLine("6. View Available Vehicles");
                Console.WriteLine("7. Transfer Vehicle");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBranch();
                        break;

                    case "2":
                        ViewBranchById();
                        break;

                    case "3":
                        ViewAllBranches();
                        break;

                    case "4":
                        UpdateBranch();
                        break;

                    case "5":
                        DeleteBranch();
                        break;

                    case "6":
                        ViewAvailableVehicles();
                        break;

                    case "7":
                        TransferVehicle();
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


        private void AddBranch()
        {
            try
            {
                Console.WriteLine("\n===== ADD BRANCH =====");

                Console.Write("Enter branch name: ");
                string branchName = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(branchName))
                {
                    Console.WriteLine("Branch name cannot be empty.");
                    return;
                }

                Console.Write("Enter city: ");
                string city = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(city))
                {
                    Console.WriteLine("City cannot be empty.");
                    return;
                }

                Branch branch = new Branch(0, branchName);
                branch.City = city;

                _branchService.AddBranch(branch);

                Console.WriteLine("Branch added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding branch: " + ex.Message);
            }
        }


        private void ViewBranchById()
        {
            try
            {
                Console.WriteLine("\n===== VIEW BRANCH =====");

                Console.Write("Enter Branch ID: ");

                if (!int.TryParse(Console.ReadLine(), out int branchId))
                {
                    Console.WriteLine("Invalid Branch ID.");
                    return;
                }

                Branch branch = _branchService.GetBranchById(branchId);

                Console.WriteLine("\n----- BRANCH DETAILS -----");
                Console.WriteLine("Branch ID: " + branch.BranchID);
                Console.WriteLine("Branch Name: " + branch.BranchName);
                Console.WriteLine("City: " + branch.City);
                Console.WriteLine(
    "Vehicle Count: " + _branchService.GetVehicleCount(branch.BranchID));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving branch: " + ex.Message);
            }
        }

        private void ViewAllBranches()
        {
            try
            {
                Console.WriteLine("\n===== ALL BRANCHES =====");

                List<Branch> branches = _branchService.GetAllBranches();

                if (branches.Count == 0)
                {
                    Console.WriteLine("No branches found.");
                    return;
                }

                foreach (Branch branch in branches)
                {
                    Console.WriteLine("\n----------------------------");
                    Console.WriteLine("Branch ID: " + branch.BranchID);
                    Console.WriteLine("Branch Name: " + branch.BranchName);
                    Console.WriteLine("City: " + branch.City);
                    Console.WriteLine(
    "Vehicle Count: " + _branchService.GetVehicleCount(branch.BranchID));
                }

                Console.WriteLine("\nTotal Branches: " + branches.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving branches: " + ex.Message);
            }
        }

        private void UpdateBranch()
        {
            try
            {
                Console.WriteLine("\n===== UPDATE BRANCH =====");

                Console.Write("Enter Branch ID: ");

                if (!int.TryParse(Console.ReadLine(), out int branchId))
                {
                    Console.WriteLine("Invalid Branch ID.");
                    return;
                }

                Branch branch = _branchService.GetBranchById(branchId);

                Console.WriteLine("\nCurrent Branch Details:");
                Console.WriteLine("Branch Name: " + branch.BranchName);
                Console.WriteLine("City: " + branch.City);

                Console.Write("\nEnter new branch name: ");
                string branchName = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(branchName))
                {
                    Console.WriteLine("Branch name cannot be empty.");
                    return;
                }

                Console.Write("Enter new city: ");
                string city = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(city))
                {
                    Console.WriteLine("City cannot be empty.");
                    return;
                }

                branch.BranchName = branchName;
                branch.City = city;

                _branchService.UpdateBranch(branch);

                Console.WriteLine("Branch updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating branch: " + ex.Message);
            }
        }

        private void DeleteBranch()
        {
            try
            {
                Console.WriteLine("\n===== DELETE BRANCH =====");

                Console.Write("Enter Branch ID: ");

                if (!int.TryParse(Console.ReadLine(), out int branchId))
                {
                    Console.WriteLine("Invalid Branch ID.");
                    return;
                }

                Branch branch = _branchService.GetBranchById(branchId);

                Console.WriteLine("\nBranch to be deleted:");
                Console.WriteLine("Branch Name: " + branch.BranchName);
                Console.WriteLine("City: " + branch.City);

                Console.Write("Confirm deletion? (Y/N): ");
                string? confirmation = Console.ReadLine();

                if (confirmation?.ToUpper() == "Y")
                {
                    _branchService.DeleteBranch(branchId);
                    Console.WriteLine("Branch deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Branch deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting branch: " + ex.Message);
            }
        }

        private void ViewAvailableVehicles()
        {
            try
            {
                Console.WriteLine("\n===== AVAILABLE VEHICLES =====");

                Console.Write("Enter Branch ID: ");

                if (!int.TryParse(Console.ReadLine(), out int branchId))
                {
                    Console.WriteLine("Invalid Branch ID.");
                    return;
                }

                List<Vehicle> vehicles =
                    _branchService.GetAvailableVehicles(branchId);

                if (vehicles.Count == 0)
                {
                    Console.WriteLine("No available vehicles in this branch.");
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
                    Console.WriteLine("Status: " + vehicle.Status);
                }

                Console.WriteLine(
                    "\nAvailable Vehicles: " + vehicles.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error retrieving available vehicles: " + ex.Message);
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

                Console.Write("Enter destination Branch ID: ");

                if (!int.TryParse(Console.ReadLine(), out int toBranchId))
                {
                    Console.WriteLine("Invalid destination Branch ID.");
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
    }
}
