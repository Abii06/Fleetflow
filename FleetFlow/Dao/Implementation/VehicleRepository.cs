
using FleetFlow.DAO.Interfaces;
using FleetFlow.Entities;
using FleetFlow.Exceptions;
using FleetFlow.Utils;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FleetFlow.DAO.Implementation
{
    public class VehicleRepository : IVehicleRepository
    {
        public void AddVehicle(Vehicle vehicle)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"INSERT INTO Vehicle
                (PlateNumber, Category, Make, Model, Mileage, BranchID, Status)
                OUTPUT INSERTED.VehicleID
                VALUES
                (@PlateNumber, @Category, @Make, @Model, @Mileage, @BranchID, @Status)";

            using SqlCommand command = new SqlCommand(query, connection);

            AddVehicleParameters(command, vehicle);

            vehicle.VehicleID = (int)command.ExecuteScalar()!;
        }

        public Vehicle? GetVehicleById(int vehicleId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Vehicle WHERE VehicleID=@VehicleID";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapVehicle(reader);
            }

            return null;
        }

        public List<Vehicle> GetAllVehicles()
        {
            List<Vehicle> vehicles = new();

            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Vehicle";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                vehicles.Add(MapVehicle(reader));
            }

            return vehicles;
        }

        public void UpdateVehicle(Vehicle vehicle)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"UPDATE Vehicle
                SET PlateNumber=@PlateNumber,
                    Category=@Category,
                    Make=@Make,
                    Model=@Model,
                    Mileage=@Mileage,
                    BranchID=@BranchID,
                    Status=@Status
                WHERE VehicleID=@VehicleID";

            using SqlCommand command = new SqlCommand(query, connection);

            AddVehicleParameters(command, vehicle);
            command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.VehicleID;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new VehicleNotFoundException("Vehicle not found.");
        }

        public void DeleteVehicle(int vehicleId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "DELETE FROM Vehicle WHERE VehicleID=@VehicleID";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new VehicleNotFoundException("Vehicle not found.");
        }

        private void AddVehicleParameters(SqlCommand command, Vehicle vehicle)
        {
            command.Parameters.Add("@PlateNumber", SqlDbType.NVarChar, 40).Value = vehicle.PlateNumber;
            command.Parameters.Add("@Category", SqlDbType.NVarChar, 60).Value = vehicle.Category;
            command.Parameters.Add("@Make", SqlDbType.NVarChar, 100).Value = (object?)vehicle.Make ?? DBNull.Value;
            command.Parameters.Add("@Model", SqlDbType.NVarChar, 100).Value = (object?)vehicle.Model ?? DBNull.Value;
            command.Parameters.Add("@Mileage", SqlDbType.Int).Value = vehicle.Mileage;
            command.Parameters.Add("@BranchID", SqlDbType.Int).Value = (object?)vehicle.BranchID ?? DBNull.Value;
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 40).Value = vehicle.Status;
        }

        private Vehicle MapVehicle(SqlDataReader reader)
        {
            string category = reader["Category"].ToString()!;

            Vehicle vehicle;

            if (category.Equals("Car", StringComparison.OrdinalIgnoreCase))
            {
                vehicle = new Car();
            }
            else if (category.Equals("Van", StringComparison.OrdinalIgnoreCase))
            {
                vehicle = new Van();
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unknown vehicle category: {category}");
            }

            vehicle.VehicleID = Convert.ToInt32(reader["VehicleID"]);
            vehicle.PlateNumber = reader["PlateNumber"].ToString()!;
            vehicle.Make = reader["Make"] == DBNull.Value ? null : reader["Make"].ToString();
            vehicle.Model = reader["Model"] == DBNull.Value ? null : reader["Model"].ToString();
            vehicle.Mileage = Convert.ToInt32(reader["Mileage"]);
            vehicle.BranchID = reader["BranchID"] == DBNull.Value
                ? null
                : Convert.ToInt32(reader["BranchID"]);
            vehicle.Status = reader["Status"].ToString()!;

            return vehicle;
        }
    }
}
