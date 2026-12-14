
using System;
using System.Collections.Generic;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using FleetFlow.Entities;
using FleetFlow.DAO.Interfaces;
using FleetFlow.Utils;

namespace FleetFlow.DAO.Implementation
{
    public class RentalRepository : IRentalRepository
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly ICustomerRepository _customerRepository;

        public RentalRepository(
            IVehicleRepository vehicleRepository,
            ICustomerRepository customerRepository)
        {
            _vehicleRepository = vehicleRepository;
            _customerRepository = customerRepository;
        }

        public void AddRental(Rental rental)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"INSERT INTO Rental
                (VehicleID, CustomerID, StartDate, ExpectedReturnDate,
                 ActualReturnDate, DailyRate)
                VALUES
                (@VehicleID, @CustomerID, @StartDate, @ExpectedReturnDate,
                 @ActualReturnDate, @DailyRate);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);
            AddRentalParameters(command, rental);

            rental.RentalID = (int)command.ExecuteScalar()!;
        }

        public Rental? GetRentalById(int rentalId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Rental WHERE RentalID=@RentalID";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@RentalID", SqlDbType.Int).Value = rentalId;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapRental(reader);
            }

            return null;
        }

        public List<Rental> GetAllRentals()
        {
            List<Rental> rentals = new List<Rental>();

            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Rental";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                rentals.Add(MapRental(reader));
            }

            return rentals;
        }

        public void UpdateRental(Rental rental)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"UPDATE Rental
                SET VehicleID=@VehicleID,
                    CustomerID=@CustomerID,
                    StartDate=@StartDate,
                    ExpectedReturnDate=@ExpectedReturnDate,
                    ActualReturnDate=@ActualReturnDate,
                    DailyRate=@DailyRate
                WHERE RentalID=@RentalID";

            using SqlCommand command = new SqlCommand(query, connection);

            AddRentalParameters(command, rental);

            command.Parameters.Add("@RentalID", SqlDbType.Int).Value =
                rental.RentalID;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException(
                    $"Rental with ID {rental.RentalID} was not found.");
        }

        public void DeleteRental(int rentalId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "DELETE FROM Rental WHERE RentalID=@RentalID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@RentalID", SqlDbType.Int).Value = rentalId;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException(
                    $"Rental with ID {rentalId} was not found.");
        }

        private void AddRentalParameters(
            SqlCommand command, Rental rental)
        {
            command.Parameters.Add("@VehicleID", SqlDbType.Int).Value =
                rental.Vehicle.VehicleID;

            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value =
                rental.Customer.CustomerID;

            command.Parameters.Add("@StartDate", SqlDbType.Date).Value =
                rental.StartDate.ToDateTime(TimeOnly.MinValue);

            command.Parameters.Add("@ExpectedReturnDate", SqlDbType.Date).Value =
                rental.ExpectedReturnDate.ToDateTime(TimeOnly.MinValue);

            command.Parameters.Add("@ActualReturnDate", SqlDbType.Date).Value =
                rental.ActualReturnDate.HasValue
                    ? rental.ActualReturnDate.Value.ToDateTime(TimeOnly.MinValue)
                    : DBNull.Value;

            command.Parameters.Add("@DailyRate", SqlDbType.Decimal).Value =
                rental.DailyRate;
        }


        private Rental MapRental(SqlDataReader reader)
        {
            int vehicleId = reader.IsDBNull(reader.GetOrdinal("VehicleID"))
                ? 0
                : reader.GetInt32(reader.GetOrdinal("VehicleID"));

            int customerId = reader.IsDBNull(reader.GetOrdinal("CustomerID"))
                ? 0
                : reader.GetInt32(reader.GetOrdinal("CustomerID"));

            if (vehicleId == 0 || customerId == 0)
                throw new InvalidOperationException(
                    "Rental record has no associated vehicle or customer.");

            Vehicle? vehicle = _vehicleRepository.GetVehicleById(vehicleId);
            Customer? customer =
                _customerRepository.GetCustomerById(customerId);

            if (vehicle == null || customer == null)
                throw new InvalidOperationException(
                    "The vehicle or customer associated with this rental was not found.");

            int rentalId = reader.GetInt32(reader.GetOrdinal("RentalID"));

            DateOnly startDate = DateOnly.FromDateTime(
                reader.GetDateTime(reader.GetOrdinal("StartDate")));

            DateOnly expectedReturnDate = DateOnly.FromDateTime(
                reader.GetDateTime(reader.GetOrdinal("ExpectedReturnDate")));

            Rental rental = new Rental(
                rentalId,
                vehicle,
                customer,
                startDate,
                expectedReturnDate);

            rental.DailyRate = reader.GetDecimal(
                reader.GetOrdinal("DailyRate"));

            int actualReturnIndex = reader.GetOrdinal("ActualReturnDate");

            if (!reader.IsDBNull(actualReturnIndex))
            {
                DateOnly returnDate = DateOnly.FromDateTime(
                    reader.GetDateTime(actualReturnIndex));

                rental.CloseRental(returnDate);
            }

            return rental;
        }
    }
}
