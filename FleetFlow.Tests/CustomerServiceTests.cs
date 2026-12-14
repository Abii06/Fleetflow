
using System;
using System.Collections.Generic;
using NUnit.Framework;
using Moq;

using FleetFlow.Entities;
using FleetFlow.Exceptions;
using FleetFlow.Services.Implementation;
using FleetFlow.DAO.Interfaces;

namespace FleetFlow.Tests
{
    [TestFixture]
    public class CustomerServiceTests
    {
        private Mock<ICustomerRepository> _customerRepositoryMock = null!;
        private CustomerService _customerService = null!;

        [SetUp]
        public void Setup()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();

            _customerService = new CustomerService(
                _customerRepositoryMock.Object);
        }

        // Helper method to create a valid customer
        private Customer CreateCustomer(
            int customerId = 0,
            string licenseNumber = "DL123456")
        {
            return new Customer(
                customerId,
                "Arun",
                "Kumar",
                licenseNumber);
        }

        // ------------------------------------------------
        // TC04 - TEST 1
        // Register customer with blank license number.
        // Expected: InvalidLicenseException
        // ------------------------------------------------

        [Test]
        public void AddCustomer_ShouldThrowInvalidLicenseException_WhenLicenseNumberIsBlank()
        {
            // Arrange
            Customer customer = new Customer();

            _customerRepositoryMock
                .Setup(repo => repo.GetAllCustomers())
                .Returns(new List<Customer>());

            // Act & Assert
            Assert.Throws<InvalidLicenseException>(
                () => _customerService.AddCustomer(customer));

            // Verify customer was not added
            _customerRepositoryMock.Verify(
                repo => repo.AddCustomer(It.IsAny<Customer>()),
                Times.Never);
        }

        // ------------------------------------------------
        // TC04 - TEST 2
        // Register customer with duplicate license number.
        // Expected: InvalidLicenseException
        // ------------------------------------------------

        [Test]
        public void AddCustomer_ShouldThrowInvalidLicenseException_WhenLicenseNumberAlreadyExists()
        {
            // Arrange
            Customer existingCustomer =
                CreateCustomer(1, "DL123456");

            Customer newCustomer =
                CreateCustomer(0, "DL123456");

            _customerRepositoryMock
                .Setup(repo => repo.GetAllCustomers())
                .Returns(new List<Customer>
                {
                    existingCustomer
                });

            // Act & Assert
            Assert.Throws<InvalidLicenseException>(
                () => _customerService.AddCustomer(newCustomer));

            // Verify customer was not added
            _customerRepositoryMock.Verify(
                repo => repo.AddCustomer(It.IsAny<Customer>()),
                Times.Never);
        }

        // ------------------------------------------------
        // TC04 - TEST 3
        // Register customer with a valid unique license.
        // Expected: Customer added successfully.
        // ------------------------------------------------

        [Test]
        public void AddCustomer_ShouldAddCustomer_WhenLicenseNumberIsValidAndUnique()
        {
            // Arrange
            Customer customer =
                CreateCustomer(0, "DL987654");

            _customerRepositoryMock
                .Setup(repo => repo.GetAllCustomers())
                .Returns(new List<Customer>());

            // Act
            _customerService.AddCustomer(customer);

            // Assert
            _customerRepositoryMock.Verify(
                repo => repo.AddCustomer(customer),
                Times.Once);
        }
    }
}
