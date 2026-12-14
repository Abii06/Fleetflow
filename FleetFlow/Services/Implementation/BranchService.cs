
using System;
using System.Collections.Generic;
using System.Linq;
using FleetFlow.Entities;
using FleetFlow.Exceptions;
using FleetFlow.DAO.Interfaces;
using FleetFlow.Services.Interfaces;

namespace FleetFlow.Services.Implementation
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branchRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public BranchService(
            IBranchRepository branchRepository,
            IVehicleRepository vehicleRepository)
        {
            _branchRepository = branchRepository ??
                throw new ArgumentNullException(nameof(branchRepository));

            _vehicleRepository = vehicleRepository ??
                throw new ArgumentNullException(nameof(vehicleRepository));
        }

        public Branch GetBranchById(int branchId)
        {
            Branch? branch = _branchRepository.GetBranchById(branchId);

            if (branch == null)
                throw new KeyNotFoundException(
                    $"Branch with ID {branchId} was not found.");

            return branch;
        }

        public List<Branch> GetAllBranches()
        {
            return _branchRepository.GetAllBranches();
        }

        public void AddBranch(Branch branchData)
        {
            if (branchData == null)
                throw new ArgumentNullException(nameof(branchData));

            if (branchData.BranchID != 0)
                throw new InvalidOperationException(
                    "New branch must not have an existing Branch ID.");

            _branchRepository.AddBranch(branchData);
        }

        public void UpdateBranch(Branch branchData)
        {
            if (branchData == null)
                throw new ArgumentNullException(nameof(branchData));

            GetBranchById(branchData.BranchID);

            _branchRepository.UpdateBranch(branchData);
        }

        public void DeleteBranch(int branchId)
        {
            Branch branch = GetBranchById(branchId);

            if (_vehicleRepository.GetAllVehicles()
                .Any(v => v.BranchID == branchId))
            {
                throw new InvalidOperationException(
                    "Cannot delete a branch that has assigned vehicles.");
            }

            _branchRepository.DeleteBranch(branchId);
        }

        public List<Vehicle> GetAvailableVehicles(int branchId)
        {
            GetBranchById(branchId);

            return _vehicleRepository.GetAllVehicles()
                .Where(v => v.BranchID == branchId &&
                            v.Status == "Available")
                .ToList();
        }

        public void TransferVehicle(int vehicleId, int toBranchId)
        {
            Vehicle? vehicle =
                _vehicleRepository.GetVehicleById(vehicleId);

            if (vehicle == null)
                throw new VehicleNotFoundException(
                    $"Vehicle with ID {vehicleId} was not found.");

            if (!vehicle.BranchID.HasValue)
                throw new BranchTransferException(
                    "Vehicle does not belong to any registered branch.");

            Branch sourceBranch = GetBranchById(vehicle.BranchID.Value);
            Branch destinationBranch = GetBranchById(toBranchId);

            if (sourceBranch.BranchID == destinationBranch.BranchID)
                throw new BranchTransferException(
                    "Vehicle is already assigned to this branch.");

            if (vehicle.Status != "Available")
                throw new BranchTransferException(
                    "Cannot transfer a vehicle while it has an open rental.");

            vehicle.BranchID = destinationBranch.BranchID;

            _vehicleRepository.UpdateVehicle(vehicle);
        }
        public int GetVehicleCount(int branchId)
        {
            GetBranchById(branchId);

            return _vehicleRepository.GetAllVehicles()
                .Count(v => v.BranchID == branchId);
        }
    }
}
