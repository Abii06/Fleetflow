
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using FleetFlow.Entities;
using FleetFlow.DAO.Interfaces;
using FleetFlow.Utils;

namespace FleetFlow.DAO.Implementation
{
    public class MaintenanceLogRepository : IMaintenanceLogRepository
    {
        private readonly IVehicleRepository _vehicleRepository;

        public MaintenanceLogRepository(IVehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository ??
                throw new ArgumentNullException(nameof(vehicleRepository));
        }

        public void AddMaintenanceLog(MaintenanceLog log)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"INSERT INTO MaintenanceLog
                (VehicleID, ServiceDate, Description, Cost)
                VALUES (@VehicleID, @ServiceDate, @Description, @Cost);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            AddParameters(command, log);

            log.LogID = (int)command.ExecuteScalar()!;
        }

        public MaintenanceLog? GetMaintenanceLogById(int logId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM MaintenanceLog WHERE LogID=@LogID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@LogID", SqlDbType.Int).Value = logId;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
                return MapMaintenanceLog(reader);

            return null;
        }

        public List<MaintenanceLog> GetAllMaintenanceLogs()
        {
            List<MaintenanceLog> logs = new List<MaintenanceLog>();

            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM MaintenanceLog";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
                logs.Add(MapMaintenanceLog(reader));

            return logs;
        }

        public void UpdateMaintenanceLog(MaintenanceLog log)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"UPDATE MaintenanceLog
                SET VehicleID=@VehicleID,
                    ServiceDate=@ServiceDate,
                    Description=@Description,
                    Cost=@Cost
                WHERE LogID=@LogID";

            using SqlCommand command = new SqlCommand(query, connection);

            AddParameters(command, log);

            command.Parameters.Add("@LogID", SqlDbType.Int).Value = log.LogID;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException(
                    $"Maintenance log with ID {log.LogID} was not found.");
        }

        public void DeleteMaintenanceLog(int logId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "DELETE FROM MaintenanceLog WHERE LogID=@LogID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@LogID", SqlDbType.Int).Value = logId;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException(
                    $"Maintenance log with ID {logId} was not found.");
        }

        private void AddParameters(
            SqlCommand command, MaintenanceLog log)
        {
            command.Parameters.Add("@VehicleID", SqlDbType.Int).Value =
                log.Vehicle.VehicleID;

            command.Parameters.Add("@ServiceDate", SqlDbType.Date).Value =
                log.ServiceDate.ToDateTime(TimeOnly.MinValue);

            command.Parameters.Add("@Description", SqlDbType.NVarChar, 200).Value =
                log.Description;

            SqlParameter costParameter =
                command.Parameters.Add("@Cost", SqlDbType.Decimal);

            costParameter.Precision = 10;
            costParameter.Scale = 2;
            costParameter.Value = log.Cost;
        }

        private MaintenanceLog MapMaintenanceLog(SqlDataReader reader)
        {
            int vehicleIndex = reader.GetOrdinal("VehicleID");

            if (reader.IsDBNull(vehicleIndex))
                throw new InvalidOperationException(
                    "Maintenance log has no associated vehicle.");

            int vehicleId = reader.GetInt32(vehicleIndex);

            Vehicle? vehicle =
                _vehicleRepository.GetVehicleById(vehicleId);

            if (vehicle == null)
                throw new InvalidOperationException(
                    "Associated vehicle was not found.");

            int dateIndex = reader.GetOrdinal("ServiceDate");
            int descriptionIndex = reader.GetOrdinal("Description");
            int costIndex = reader.GetOrdinal("Cost");

            if (reader.IsDBNull(dateIndex) ||
                reader.IsDBNull(descriptionIndex) ||
                reader.IsDBNull(costIndex))
            {
                throw new InvalidOperationException(
                    "Maintenance log contains incomplete data.");
            }

            MaintenanceLog log = new MaintenanceLog();

            log.LogID = reader.GetInt32(reader.GetOrdinal("LogID"));
            log.Vehicle = vehicle;

            log.ServiceDate = DateOnly.FromDateTime(
                reader.GetDateTime(dateIndex));

            log.Description = reader.GetString(descriptionIndex);
            log.Cost = reader.GetDecimal(costIndex);

            return log;
        }
    }
}
