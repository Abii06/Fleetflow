
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.DAO.Interfaces
{
    public interface ICustomerRepository
    {
        void AddCustomer(Customer customer);
        Customer? GetCustomerById(int customerId);
        List<Customer> GetAllCustomers();
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(int customerId);
    }
}
