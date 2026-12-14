
using FleetFlow.Entities;

namespace FleetFlow.DAO.Interfaces
{
    public interface IBranchRepository
    {
        void AddBranch(Branch branch);

        Branch? GetBranchById(int branchId);

        List<Branch> GetAllBranches();

        void UpdateBranch(Branch branch);

        void DeleteBranch(int branchId);
    }
}
