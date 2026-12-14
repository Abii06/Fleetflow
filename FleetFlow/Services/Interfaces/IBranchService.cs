
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.Services.Interfaces
{
    public interface IBranchService
    {
        Branch GetBranchById(int branchId);

        List<Branch> GetAllBranches();

        void AddBranch(Branch branchData);

        void UpdateBranch(Branch branchData);

        void DeleteBranch(int branchId);

        List<Vehicle> GetAvailableVehicles(int branchId);

        void TransferVehicle(int vehicleId, int toBranchId);

        int GetVehicleCount(int branchId);

    }
}
