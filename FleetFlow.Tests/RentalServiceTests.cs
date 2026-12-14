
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
    public class RentalServiceTests
    {
        private Mock<IRentalRepository> _rentalRepositoryMock = null!;
        private Mock<IVehicleRepository> _vehicleRepositoryMock = null!;
        private Mock<ICustomerRepository> _customerRepositoryMock = null!;

        private RentalService _rentalService = null!;

        [SetUp]
        public void Setup()
        {
            _rentalRepositoryMock = new Mock<IRentalRepository>();
            _vehicleRepositoryMock = new Mock<IVehicleRepository>();
            _customerRepositoryMock = new Mock<ICustomerRepository>();

            _rentalService = new RentalService(
                _rentalRepositoryMock.Object,
                _vehicleRepositoryMock.Object,
                _customerRepositoryMock.Object);
        }

        // Helper method to create a sample vehicle
        private Car CreateVehicle(
            int vehicleId = 1,
            string status = "Available",
            int mileage = 1000)
        {
            return new Car(
                vehicleId,
                "TN123456",
                mileage,
                status,
                5);
        }

        // Helper method to create a sample customer
        private Customer CreateCustomer()
        {
            return new Customer(
                1,
                "Arun",
                "Kumar",
                "DL123456");
        }

        // Helper method to create a valid rental
        private Rental CreateRental(
            Vehicle vehicle,
            Customer customer)
        {
            return new Rental(
                0,
                vehicle,
                customer,
                DateOnly.FromDateTime(DateTime.Today),
                DateOnly.FromDateTime(DateTime.Today.AddDays(5)));
        }

        // ------------------------------------------------
        // TC01 - RENTAL
        // Rent a vehicle whose status is not Available.
        // Expected: VehicleUnavailableException
        // ------------------------------------------------

        [Test]
        public void AddRental_ShouldThrowVehicleUnavailableException_WhenVehicleIsUnavailable()
        {
            // Arrange
            Car vehicle = CreateVehicle(status: "Unavailable");
            Customer customer = CreateCustomer();

            Rental rental = CreateRental(vehicle, customer);

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(vehicle.VehicleID))
                .Returns(vehicle);

            _customerRepositoryMock
                .Setup(repo => repo.GetCustomerById(customer.CustomerID))
                .Returns(customer);

            // Act & Assert
            Assert.Throws<VehicleUnavailableException>(
                () => _rentalService.AddRental(rental));

            // Verify rental was not saved
            _rentalRepositoryMock.Verify(
                repo => repo.AddRental(It.IsAny<Rental>()),
                Times.Never);
        }

        // ------------------------------------------------
        // TC02 - RENTAL
        // Expected return date is on or before start date.
        // Expected: InvalidRentalPeriodException
        // ------------------------------------------------

        [Test]
        public void RentalConstructor_ShouldThrowInvalidRentalPeriodException_WhenExpectedReturnDateIsInvalid()
        {
            // Arrange
            Car vehicle = CreateVehicle();
            Customer customer = CreateCustomer();

            DateOnly startDate =
                DateOnly.FromDateTime(DateTime.Today);

            DateOnly expectedReturnDate =
                startDate;

            // Act & Assert
            InvalidRentalPeriodException exception =
                Assert.Throws<InvalidRentalPeriodException>(
                    () => new Rental(
                        0,
                        vehicle,
                        customer,
                        startDate,
                        expectedReturnDate))!;

            Assert.That(
                exception.Message,
                Is.EqualTo(
                    "Expected return date must be after the start date."));
        }

        // ------------------------------------------------
        // TC03 - RENTAL
        // Customer has an unresolved overdue rental.
        // Expected: OverdueRentalException
        // ------------------------------------------------

        [Test]
        public void AddRental_ShouldThrowOverdueRentalException_WhenCustomerHasOverdueRental()
        {
            // Arrange
            Car vehicle = CreateVehicle();
            Customer customer = CreateCustomer();

            Rental newRental = CreateRental(vehicle, customer);

            DateOnly today =
                DateOnly.FromDateTime(DateTime.Today);

            Rental overdueRental = new Rental(
                10,
                vehicle,
                customer,
                today.AddDays(-10),
                today.AddDays(-5));

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(vehicle.VehicleID))
                .Returns(vehicle);

            _customerRepositoryMock
                .Setup(repo => repo.GetCustomerById(customer.CustomerID))
                .Returns(customer);

            _rentalRepositoryMock
                .Setup(repo => repo.GetAllRentals())
                .Returns(new List<Rental>
                {
                    overdueRental
                });

            // Act & Assert
            Assert.Throws<OverdueRentalException>(
                () => _rentalService.AddRental(newRental));

            // Verify new rental was not saved
            _rentalRepositoryMock.Verify(
                repo => repo.AddRental(It.IsAny<Rental>()),
                Times.Never);
        }

        // ------------------------------------------------
        // TC05 - MAINTENANCE
        // Vehicle has exceeded maintenance mileage.
        // Expected: MaintenanceOverdueException
        // ------------------------------------------------

        [Test]
        public void AddRental_ShouldThrowMaintenanceOverdueException_WhenMaintenanceIsOverdue()
        {
            // Arrange
            Car vehicle = CreateVehicle(mileage: 6001);
            Customer customer = CreateCustomer();

            Rental rental = CreateRental(vehicle, customer);

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(vehicle.VehicleID))
                .Returns(vehicle);

            _customerRepositoryMock
                .Setup(repo => repo.GetCustomerById(customer.CustomerID))
                .Returns(customer);

            // LastServiceMileage is initially 0.
            // Current mileage is 6001, which exceeds 5000.

            // Act & Assert
            Assert.Throws<MaintenanceOverdueException>(
                () => _rentalService.AddRental(rental));

            // Verify rental was not saved
            _rentalRepositoryMock.Verify(
                repo => repo.AddRental(It.IsAny<Rental>()),
                Times.Never);
        }

        // ------------------------------------------------
        // TC10 - SERVICE
        // Create a rental with mocked repositories.
        // Expected:
        // Rental saved once and vehicle becomes unavailable.
        // ------------------------------------------------

        [Test]
        public void AddRental_ShouldSaveRentalAndMarkVehicleUnavailable_WhenRentalIsValid()
        {
            // Arrange
            Car vehicle = CreateVehicle();
            Customer customer = CreateCustomer();

            Rental rental = CreateRental(vehicle, customer);

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(vehicle.VehicleID))
                .Returns(vehicle);

            _customerRepositoryMock
                .Setup(repo => repo.GetCustomerById(customer.CustomerID))
                .Returns(customer);

            _rentalRepositoryMock
                .Setup(repo => repo.GetAllRentals())
                .Returns(new List<Rental>());

            // Act
            _rentalService.AddRental(rental);

            // Assert: Rental saved exactly once
            _rentalRepositoryMock.Verify(
                repo => repo.AddRental(rental),
                Times.Once);

            // Assert: Vehicle status changed
            Assert.That(
                vehicle.Status,
                Is.EqualTo("Unavailable"));

            // Assert: Vehicle updated exactly once
            _vehicleRepositoryMock.Verify(
                repo => repo.UpdateVehicle(vehicle),
                Times.Once);

            // Assert: Daily rate calculated
            Assert.That(
                rental.DailyRate,
                Is.EqualTo(500m));
        }
    }
}
