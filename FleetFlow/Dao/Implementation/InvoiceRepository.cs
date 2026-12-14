
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using FleetFlow.Entities;
using FleetFlow.DAO.Interfaces;
using FleetFlow.Utils;

namespace FleetFlow.DAO.Implementation
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly IRentalRepository _rentalRepository;

        public InvoiceRepository(IRentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository ??
                throw new ArgumentNullException(nameof(rentalRepository));
        }

        public void AddInvoice(Invoice invoice)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"INSERT INTO Invoice
                (RentalID, TotalAmount, LateFee, IssuedDate)
                VALUES (@RentalID, @TotalAmount, @LateFee, @IssuedDate);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            AddParameters(command, invoice);

            invoice.InvoiceID = (int)command.ExecuteScalar()!;
        }

        public Invoice? GetInvoiceById(int invoiceId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Invoice WHERE InvoiceID=@InvoiceID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
                return MapInvoice(reader);

            return null;
        }

        public List<Invoice> GetAllInvoices()
        {
            List<Invoice> invoices = new List<Invoice>();

            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "SELECT * FROM Invoice";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
                invoices.Add(MapInvoice(reader));

            return invoices;
        }

        public void UpdateInvoice(Invoice invoice)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = @"UPDATE Invoice
                SET RentalID=@RentalID,
                    TotalAmount=@TotalAmount,
                    LateFee=@LateFee,
                    IssuedDate=@IssuedDate
                WHERE InvoiceID=@InvoiceID";

            using SqlCommand command = new SqlCommand(query, connection);

            AddParameters(command, invoice);

            command.Parameters.Add("@InvoiceID", SqlDbType.Int).Value =
                invoice.InvoiceID;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException(
                    $"Invoice with ID {invoice.InvoiceID} was not found.");
        }

        public void DeleteInvoice(int invoiceId)
        {
            using SqlConnection connection = DBConnection.getConnection();
            connection.Open();

            string query = "DELETE FROM Invoice WHERE InvoiceID=@InvoiceID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
                throw new KeyNotFoundException(
                    $"Invoice with ID {invoiceId} was not found.");
        }

        private void AddParameters(SqlCommand command, Invoice invoice)
        {
            command.Parameters.Add("@RentalID", SqlDbType.Int).Value =
                invoice.Rental.RentalID;

            SqlParameter totalParameter =
                command.Parameters.Add("@TotalAmount", SqlDbType.Decimal);
            totalParameter.Precision = 10;
            totalParameter.Scale = 2;
            totalParameter.Value = invoice.TotalAmount;

            SqlParameter lateFeeParameter =
                command.Parameters.Add("@LateFee", SqlDbType.Decimal);
            lateFeeParameter.Precision = 10;
            lateFeeParameter.Scale = 2;
            lateFeeParameter.Value = invoice.LateFee;

            command.Parameters.Add("@IssuedDate", SqlDbType.Date).Value =
                invoice.IssuedDate.ToDateTime(TimeOnly.MinValue);
        }

        private Invoice MapInvoice(SqlDataReader reader)
        {
            int rentalIndex = reader.GetOrdinal("RentalID");
            int totalIndex = reader.GetOrdinal("TotalAmount");
            int lateFeeIndex = reader.GetOrdinal("LateFee");
            int dateIndex = reader.GetOrdinal("IssuedDate");

            if (reader.IsDBNull(rentalIndex) ||
                reader.IsDBNull(totalIndex) ||
                reader.IsDBNull(lateFeeIndex) ||
                reader.IsDBNull(dateIndex))
            {
                throw new InvalidOperationException(
                    "Invoice contains incomplete data.");
            }

            int rentalId = reader.GetInt32(rentalIndex);

            Rental? rental = _rentalRepository.GetRentalById(rentalId);

            if (rental == null)
                throw new InvalidOperationException(
                    "Associated rental was not found.");

            Invoice invoice = new Invoice();

            invoice.InvoiceID =
                reader.GetInt32(reader.GetOrdinal("InvoiceID"));

            invoice.Rental = rental;
            invoice.TotalAmount = reader.GetDecimal(totalIndex);
            invoice.LateFee = reader.GetDecimal(lateFeeIndex);

            invoice.IssuedDate = DateOnly.FromDateTime(
                reader.GetDateTime(dateIndex));

            return invoice;
        }
    }
}
