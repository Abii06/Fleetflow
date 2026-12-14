
using System;
using System.Collections.Generic;
using NUnit.Framework;

using FleetFlow.Entities;
using FleetFlow.Reports;

namespace FleetFlow.Tests
{
    [TestFixture]
    public class ReportGeneratorTests
    {
        private ReportGenerator _reportGenerator = null!;

        [SetUp]
        public void Setup()
        {
            _reportGenerator = new ReportGenerator();
        }

        private Car CreateCar(int vehicleId = 1, int mileage = 1000)
        {
            return new Car(
                vehicleId,
                "TN123456",
                mileage,
                "Available",
                5);
        }

        private Customer CreateCustomer()
        {
            return new Customer(
                1,
                "Arun",
                "Kumar",
                "DL123456");
        }

        private Rental CreateRental(
            Vehicle vehicle,
            Customer customer,
            DateOnly startDate,
            DateOnly expectedReturnDate)
        {
            return new Rental(
                0,
                vehicle,
                customer,
                startDate,
                expectedReturnDate);
        }

        // ==========================================
        // TC09 - TEST 1
        // Get overdue rentals with normal data
        // ==========================================

        [Test]
        public void GetOverdueRentals_ShouldReturnOnlyOverdueRentals()
        {
            // Arrange
            DateOnly today =
                DateOnly.FromDateTime(DateTime.Today);

            Car vehicle = CreateCar();
            Customer customer = CreateCustomer();

            Rental overdueRental = CreateRental(
                vehicle,
                customer,
                today.AddDays(-10),
                today.AddDays(-5));

            Rental activeRental = CreateRental(
                vehicle,
                customer,
                today,
                today.AddDays(5));

            List<Rental> rentals = new List<Rental>
            {
                overdueRental,
                activeRental
            };

            // Act
            List<Rental> result =
                _reportGenerator.GetOverdueRentals(rentals);

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0], Is.EqualTo(overdueRental));
        }

        // ==========================================
        // TC09 - TEST 2
        // Get overdue rentals with empty data
        // ==========================================

        [Test]
        public void GetOverdueRentals_ShouldReturnEmptyList_WhenNoRentalsExist()
        {
            // Arrange
            List<Rental> rentals = new List<Rental>();

            // Act
            List<Rental> result =
                _reportGenerator.GetOverdueRentals(rentals);

            // Assert
            Assert.That(result, Is.Empty);
        }

        // ==========================================
        // TC09 - TEST 3
        // Get vehicles due for maintenance
        // ==========================================

        [Test]
        public void GetVehiclesDueForMaintenance_ShouldReturnOnlyEligibleVehicles()
        {
            // Arrange
            Car vehicleDue = CreateCar(1, 6001);
            Car vehicleNotDue = CreateCar(2, 3000);

            List<Vehicle> vehicles = new List<Vehicle>
            {
                vehicleDue,
                vehicleNotDue
            };

            // Act
            List<Vehicle> result =
                _reportGenerator.GetVehiclesDueForMaintenance(
                    vehicles, 5000);

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0], Is.EqualTo(vehicleDue));
        }

        // ==========================================
        // TC09 - TEST 4
        // Maintenance report with empty data
        // ==========================================

        [Test]
        public void GetVehiclesDueForMaintenance_ShouldReturnEmptyList_WhenFleetIsEmpty()
        {
            // Arrange
            List<Vehicle> vehicles = new List<Vehicle>();

            // Act
            List<Vehicle> result =
                _reportGenerator.GetVehiclesDueForMaintenance(
                    vehicles, 5000);

            // Assert
            Assert.That(result, Is.Empty);
        }

        // ==========================================
        // TC09 - TEST 5
        // Average rental duration by category
        // ==========================================

        [Test]
        public void GetAverageRentalDurationByCategory_ShouldCalculateAverageDuration()
        {
            // Arrange
            DateOnly today =
                DateOnly.FromDateTime(DateTime.Today);

            Car car = CreateCar();
            Customer customer = CreateCustomer();

            Rental firstRental = CreateRental(
                car,
                customer,
                today.AddDays(-10),
                today.AddDays(5));

            firstRental.CloseRental(today.AddDays(-6));

            Rental secondRental = CreateRental(
                car,
                customer,
                today.AddDays(-8),
                today.AddDays(5));

            secondRental.CloseRental(today.AddDays(-4));

            List<Rental> rentals = new List<Rental>
            {
                firstRental,
                secondRental
            };

            // Act
            Dictionary<string, double> result =
                _reportGenerator.GetAverageRentalDurationByCategory(
                    rentals);

            // Assert
            Assert.That(result.ContainsKey("Car"), Is.True);
            Assert.That(result["Car"], Is.EqualTo(4.0));
        }

        // ==========================================
        // TC09 - TEST 6
        // Average duration with empty data
        // ==========================================

        [Test]
        public void GetAverageRentalDurationByCategory_ShouldReturnEmptyDictionary_WhenNoRentalsExist()
        {
            // Arrange
            List<Rental> rentals = new List<Rental>();

            // Act
            Dictionary<string, double> result =
                _reportGenerator.GetAverageRentalDurationByCategory(
                    rentals);

            // Assert
            Assert.That(result, Is.Empty);
        }
    }
}
