
using System.Data;
using Microsoft.Data.SqlClient;
using FleetFlow.Entities;
using FleetFlow.DAO.Interfaces;
using FleetFlow.Utils;

namespace ConsoleApp.DAO.Implementation
{
    public class BranchRepository : IBranchRepository
    {
        public void AddBranch(Branch branch)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"INSERT INTO Branch (BranchName, City)
                             OUTPUT INSERTED.BranchID
                             VALUES (@BranchName, @City)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@BranchName", SqlDbType.NVarChar, 200).Value = branch.BranchName;
            command.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value =
                (object?)branch.City ?? DBNull.Value;

            branch.BranchID = (int)command.ExecuteScalar()!;
        }

        public Branch? GetBranchById(int branchId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Branch WHERE BranchID=@BranchID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@BranchID", SqlDbType.Int).Value = branchId;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapBranch(reader);
            }

            return null;
        }

        public List<Branch> GetAllBranches()
        {
            List<Branch> branches = new();

            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Branch";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                branches.Add(MapBranch(reader));
            }

            return branches;
        }

        public void UpdateBranch(Branch branch)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"UPDATE Branch
                             SET BranchName=@BranchName, City=@City
                             WHERE BranchID=@BranchID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@BranchID", SqlDbType.Int).Value = branch.BranchID;
            command.Parameters.Add("@BranchName", SqlDbType.NVarChar, 200).Value = branch.BranchName;
            command.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value =
                (object?)branch.City ?? DBNull.Value;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException("Branch not found.");
        }

        public void DeleteBranch(int branchId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "DELETE FROM Branch WHERE BranchID=@BranchID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@BranchID", SqlDbType.Int).Value = branchId;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException("Branch not found.");
        }

        private Branch MapBranch(SqlDataReader reader)
        {
            Branch branch = new Branch(
                Convert.ToInt32(reader["BranchID"]),
                reader["BranchName"].ToString()!
            );

            branch.City = reader["City"] == DBNull.Value
                ? null
                : reader["City"].ToString();

            return branch;
        }
    }
}
