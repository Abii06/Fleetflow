
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using FleetFlow.Entities;
using FleetFlow.DAO.Interfaces;
using FleetFlow.Utils;

namespace FleetFlow.DAO.Implementation
{
    public class CustomerRepository : ICustomerRepository
    {
        public void AddCustomer(Customer customer)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"INSERT INTO Customer
                            (FirstName, LastName, LicenseNumber, Phone)
                            VALUES (@FirstName, @LastName, @LicenseNumber, @Phone);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            AddCustomerParameters(command, customer);

            customer.CustomerID = (int)command.ExecuteScalar()!;
        }

        public Customer? GetCustomerById(int customerId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Customer WHERE CustomerID=@CustomerID";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapCustomer(reader);
            }

            return null;
        }

        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Customer";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                customers.Add(MapCustomer(reader));
            }

            return customers;
        }

        public void UpdateCustomer(Customer customer)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"UPDATE Customer
                            SET FirstName=@FirstName,
                                LastName=@LastName,
                                LicenseNumber=@LicenseNumber,
                                Phone=@Phone
                            WHERE CustomerID=@CustomerID";

            using SqlCommand command = new SqlCommand(query, connection);

            AddCustomerParameters(command, customer);
            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customer.CustomerID;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new KeyNotFoundException(
                    "Customer not found with ID: " + customer.CustomerID);
            }
        }

        public void DeleteCustomer(int customerId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "DELETE FROM Customer WHERE CustomerID=@CustomerID";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new KeyNotFoundException(
                    "Customer not found with ID: " + customerId);
            }
        }

        private void AddCustomerParameters(SqlCommand command, Customer customer)
        {
            command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value =
                customer.FirstName;

            command.Parameters.Add("@LastName", SqlDbType.NVarChar, 100).Value =
                customer.LastName;

            command.Parameters.Add("@LicenseNumber", SqlDbType.NVarChar, 60).Value =
                customer.LicenseNumber;

            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 40).Value =
                (object?)customer.Phone ?? DBNull.Value;
        }

        private Customer MapCustomer(SqlDataReader reader)
        {
            Customer customer = new Customer();

            customer.CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID"));
            customer.FirstName = reader["FirstName"].ToString()!;
            customer.LastName = reader["LastName"].ToString()!;
            customer.LicenseNumber = reader["LicenseNumber"].ToString()!;

            int phoneIndex = reader.GetOrdinal("Phone");

            customer.Phone = reader.IsDBNull(phoneIndex)
                ? null
                : reader.GetString(phoneIndex);

            return customer;
        }
    }
}
