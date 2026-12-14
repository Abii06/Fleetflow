
using System;
using System.Collections.Generic;
using FleetFlow.Services.Interfaces;
using FleetFlow.Entities;

namespace FleetFlow
{
    public class CustomerModule
    {
        private readonly ICustomerService _customerService;

        public CustomerModule(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("       CUSTOMER MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. View Customer By ID");
                Console.WriteLine("3. View All Customers");
                Console.WriteLine("4. Update Customer");
                Console.WriteLine("5. Delete Customer");
                Console.WriteLine("6. Validate Customer License");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCustomer();
                        break;

                    case "2":
                        ViewCustomerById();
                        break;

                    case "3":
                        ViewAllCustomers();
                        break;

                    case "4":
                        UpdateCustomer();
                        break;

                    case "5":
                        DeleteCustomer();
                        break;

                    case "6":
                        ValidateCustomerLicense();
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

        private void AddCustomer()
        {
            try
            {
                Console.WriteLine("\n===== ADD CUSTOMER =====");

                Console.Write("Enter first name: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Enter last name: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Enter license number: "); 
                string licenseNumber = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(licenseNumber))
                {
                    Console.WriteLine("License number cannot be empty.");
                    return;
                }

                Console.Write("Enter phone number: ");
                string? phone = Console.ReadLine();

                Customer customer = new Customer(
                    0,
                    firstName,
                    lastName,
                    licenseNumber
                );

                customer.Phone = phone;

                _customerService.AddCustomer(customer);

                Console.WriteLine("Customer added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding customer: " + ex.Message);
            }
        }

        private void ViewCustomerById()
        {
            try
            {
                Console.WriteLine("\n===== VIEW CUSTOMER =====");

                Console.Write("Enter Customer ID: ");

                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }

                Customer customer =
                    _customerService.GetCustomerById(customerId);

                DisplayCustomer(customer);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving customer: " + ex.Message);
            }
        }

        private void ViewAllCustomers()
        {
            try
            {
                Console.WriteLine("\n===== ALL CUSTOMERS =====");

                List<Customer> customers =
                    _customerService.GetAllCustomers();

                if (customers.Count == 0)
                {
                    Console.WriteLine("No customers found.");
                    return;
                }

                foreach (Customer customer in customers)
                {
                    DisplayCustomer(customer);
                }

                Console.WriteLine("\nTotal Customers: " + customers.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving customers: " + ex.Message);
            }
        }

        private void UpdateCustomer()
        {
            try
            {
                Console.WriteLine("\n===== UPDATE CUSTOMER =====");

                Console.Write("Enter Customer ID: ");

                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }

                Customer customer =
                    _customerService.GetCustomerById(customerId);

                Console.WriteLine("\nCurrent Customer Details:");
                DisplayCustomer(customer);

                Console.Write("\nEnter new first name: ");
                customer.FirstName = Console.ReadLine() ?? "";

                Console.Write("Enter new last name: ");
                customer.LastName = Console.ReadLine() ?? "";

                Console.Write("Enter new license number: ");
                customer.LicenseNumber = Console.ReadLine() ?? "";

                Console.Write("Enter new phone number: ");
                customer.Phone = Console.ReadLine();

                _customerService.UpdateCustomer(customer);

                Console.WriteLine("Customer updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating customer: " + ex.Message);
            }
        }

        private void DeleteCustomer()
        {
            try
            {
                Console.WriteLine("\n===== DELETE CUSTOMER =====");

                Console.Write("Enter Customer ID: ");

                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }

                Customer customer =
                    _customerService.GetCustomerById(customerId);

                Console.WriteLine("\nCustomer to be deleted:");
                DisplayCustomer(customer);

                Console.Write("Confirm deletion? (Y/N): ");
                string? confirmation = Console.ReadLine();

                if (confirmation?.ToUpper() == "Y")
                {
                    _customerService.DeleteCustomer(customerId);

                    Console.WriteLine("Customer deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Customer deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting customer: " + ex.Message);
            }
        }

        private void ValidateCustomerLicense()
        {
            try
            {
                Console.WriteLine("\n===== VALIDATE CUSTOMER LICENSE =====");

                Console.Write("Enter Customer ID: ");

                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }

                bool isValid =
                    _customerService.ValidateCustomerLicense(customerId);

                if (isValid)
                {
                    Console.WriteLine("Customer license is valid.");
                }
                else
                {
                    Console.WriteLine("Customer license is invalid.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error validating customer license: " + ex.Message);
            }
        }

        private void DisplayCustomer(Customer customer)
        {
            Console.WriteLine("\n----------------------------");
            Console.WriteLine("Customer ID: " + customer.CustomerID);
            Console.WriteLine("First Name: " + customer.FirstName);
            Console.WriteLine("Last Name: " + customer.LastName);
            Console.WriteLine("License Number: " + customer.LicenseNumber);
            Console.WriteLine("Phone: " + (customer.Phone ?? "Not provided"));
            Console.WriteLine("----------------------------");
        }
    }
}
