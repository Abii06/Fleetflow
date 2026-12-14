
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.Services.Interfaces
{
    public interface ICustomerService
    {
        Customer GetCustomerById(int customerId);

        List<Customer> GetAllCustomers();

        void AddCustomer(Customer customerData);

        void UpdateCustomer(Customer customerData);

        void DeleteCustomer(int customerId);

        bool ValidateCustomerLicense(int customerId);

    }
}
