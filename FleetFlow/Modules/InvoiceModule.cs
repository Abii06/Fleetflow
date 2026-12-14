
using System;
using System.Collections.Generic;
using FleetFlow.Services.Interfaces;
using FleetFlow.Entities;

namespace FleetFlow
{
    public class InvoiceModule
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IRentalService _rentalService;

        public InvoiceModule(
            IInvoiceService invoiceService,
            IRentalService rentalService)
        {
            _invoiceService = invoiceService;
            _rentalService = rentalService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("         INVOICE MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add Invoice");
                Console.WriteLine("2. View Invoice By ID");
                Console.WriteLine("3. View All Invoices");
                Console.WriteLine("4. Update Invoice");
                Console.WriteLine("5. Delete Invoice");
                Console.WriteLine("6. Generate Invoice");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddInvoice();
                        break;

                    case "2":
                        ViewInvoiceById();
                        break;

                    case "3":
                        ViewAllInvoices();
                        break;

                    case "4":
                        UpdateInvoice();
                        break;

                    case "5":
                        DeleteInvoice();
                        break;

                    case "6":
                        GenerateInvoice();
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

        private void AddInvoice()
        {
            try
            {
                Console.WriteLine("\n===== ADD INVOICE =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                Rental rental = _rentalService.GetRentalById(rentalId);

                Console.Write("Enter total amount: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal totalAmount))
                {
                    Console.WriteLine("Invalid total amount.");
                    return;
                }

                Console.Write("Enter late fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal lateFee))
                {
                    Console.WriteLine("Invalid late fee.");
                    return;
                }

                Console.Write("Enter issued date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly issuedDate))
                {
                    Console.WriteLine("Invalid issued date.");
                    return;
                }

                Invoice invoice = new Invoice();

                invoice.Rental = rental;
                invoice.TotalAmount = totalAmount;
                invoice.LateFee = lateFee;
                invoice.IssuedDate = issuedDate;

                _invoiceService.AddInvoice(invoice);

                Console.WriteLine("Invoice added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding invoice: " + ex.Message);
            }
        }

        private void ViewInvoiceById()
        {
            try
            {
                Console.WriteLine("\n===== VIEW INVOICE =====");

                Console.Write("Enter Invoice ID: ");

                if (!int.TryParse(Console.ReadLine(), out int invoiceId))
                {
                    Console.WriteLine("Invalid Invoice ID.");
                    return;
                }

                Invoice invoice = _invoiceService.GetInvoiceById(invoiceId);

                DisplayInvoice(invoice);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving invoice: " + ex.Message);
            }
        }

        private void ViewAllInvoices()
        {
            try
            {
                Console.WriteLine("\n===== ALL INVOICES =====");

                List<Invoice> invoices = _invoiceService.GetAllInvoices();

                if (invoices.Count == 0)
                {
                    Console.WriteLine("No invoices found.");
                    return;
                }

                foreach (Invoice invoice in invoices)
                {
                    DisplayInvoice(invoice);
                }

                Console.WriteLine("\nTotal Invoices: " + invoices.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving invoices: " + ex.Message);
            }
        }

        private void UpdateInvoice()
        {
            try
            {
                Console.WriteLine("\n===== UPDATE INVOICE =====");

                Console.Write("Enter Invoice ID: ");

                if (!int.TryParse(Console.ReadLine(), out int invoiceId))
                {
                    Console.WriteLine("Invalid Invoice ID.");
                    return;
                }

                Invoice invoice = _invoiceService.GetInvoiceById(invoiceId);

                Console.WriteLine("\nCurrent Invoice Details:");
                DisplayInvoice(invoice);

                Console.Write("Enter new total amount: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal totalAmount))
                {
                    Console.WriteLine("Invalid total amount.");
                    return;
                }

                Console.Write("Enter new late fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal lateFee))
                {
                    Console.WriteLine("Invalid late fee.");
                    return;
                }

                Console.Write("Enter new issued date (yyyy-MM-dd): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly issuedDate))
                {
                    Console.WriteLine("Invalid issued date.");
                    return;
                }

                invoice.TotalAmount = totalAmount;
                invoice.LateFee = lateFee;
                invoice.IssuedDate = issuedDate;

                _invoiceService.UpdateInvoice(invoice);

                Console.WriteLine("Invoice updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating invoice: " + ex.Message);
            }
        }

        private void DeleteInvoice()
        {
            try
            {
                Console.WriteLine("\n===== DELETE INVOICE =====");

                Console.Write("Enter Invoice ID: ");

                if (!int.TryParse(Console.ReadLine(), out int invoiceId))
                {
                    Console.WriteLine("Invalid Invoice ID.");
                    return;
                }

                Invoice invoice = _invoiceService.GetInvoiceById(invoiceId);

                Console.WriteLine("\nInvoice to be deleted:");
                DisplayInvoice(invoice);

                Console.Write("Confirm deletion? (Y/N): ");
                string? confirmation = Console.ReadLine();

                if (confirmation?.ToUpper() == "Y")
                {
                    _invoiceService.DeleteInvoice(invoiceId);

                    Console.WriteLine("Invoice deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Invoice deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting invoice: " + ex.Message);
            }
        }

        private void GenerateInvoice()
        {
            try
            {
                Console.WriteLine("\n===== GENERATE INVOICE =====");

                Console.Write("Enter Rental ID: ");

                if (!int.TryParse(Console.ReadLine(), out int rentalId))
                {
                    Console.WriteLine("Invalid Rental ID.");
                    return;
                }

                _invoiceService.GenerateInvoice(rentalId);

                Console.WriteLine("Invoice generated successfully!");

                Console.WriteLine(
                    "Calculated Invoice Total: Rs." +
                    _invoiceService.CalculateInvoiceTotal(
                        GetGeneratedInvoiceId(rentalId)
                    )
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating invoice: " + ex.Message);
            }
        }

        private int GetGeneratedInvoiceId(int rentalId)
        {
            List<Invoice> invoices = _invoiceService.GetAllInvoices();

            foreach (Invoice invoice in invoices)
            {
                if (invoice.Rental != null &&
                    invoice.Rental.RentalID == rentalId)
                {
                    return invoice.InvoiceID;
                }
            }

            throw new Exception("Generated invoice could not be found.");
        }

        private void DisplayInvoice(Invoice invoice)
        {
            Console.WriteLine("\n----------------------------");
            Console.WriteLine("Invoice ID: " + invoice.InvoiceID);

            Console.WriteLine(
                "Rental ID: " +
                (invoice.Rental?.RentalID.ToString() ?? "Not available")
            );

            Console.WriteLine("Total Amount: Rs." + invoice.TotalAmount);
            Console.WriteLine("Late Fee: Rs." + invoice.LateFee);
            Console.WriteLine("Issued Date: " + invoice.IssuedDate);
            Console.WriteLine("----------------------------");
        }
    }
}
