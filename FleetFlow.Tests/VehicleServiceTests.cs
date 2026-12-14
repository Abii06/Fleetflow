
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
    public class VehicleServiceTests
    {
        private Mock<IVehicleRepository> _vehicleRepositoryMock = null!;
        private VehicleService _vehicleService = null!;

        [SetUp]
        public void Setup()
        {
            _vehicleRepositoryMock = new Mock<IVehicleRepository>();

            _vehicleService = new VehicleService(
                _vehicleRepositoryMock.Object);
        }

        [Test]
        public void GetAllVehicles_ShouldReturnAllVehicles()
        {
            // Arrange
            List<Vehicle> vehicles = new List<Vehicle>();

            _vehicleRepositoryMock
                .Setup(repo => repo.GetAllVehicles())
                .Returns(vehicles);

            // Act
            List<Vehicle> result = _vehicleService.GetAllVehicles();

            // Assert
            Assert.That(result, Is.EqualTo(vehicles));
        }

        // TC06: Record mileage lower than current mileage
        [Test]
        public void RecordVehicleMileage_ShouldThrowException_WhenNewMileageIsLower()
        {
            // Arrange
            Car vehicle = new Car(
                1, "TN123456", 5000, "Available", 5);

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(1))
                .Returns(vehicle);

            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => _vehicleService.RecordVehicleMileage(1, 4000));

            Assert.That(vehicle.Mileage, Is.EqualTo(5000));

            _vehicleRepositoryMock.Verify(
                repo => repo.UpdateVehicle(It.IsAny<Vehicle>()),
                Times.Never);
        }

        // TC08: Look up a vehicle that does not exist
        [Test]
        public void GetVehicleById_ShouldThrowVehicleNotFoundException_WhenVehicleDoesNotExist()
        {
            // Arrange
            int vehicleId = 99;

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(vehicleId))
                .Returns((Vehicle?)null);

            // Act & Assert
            VehicleNotFoundException exception =
                Assert.Throws<VehicleNotFoundException>(
                    () => _vehicleService.GetVehicleById(vehicleId))!;

            Assert.That(
                exception.Message,
                Is.EqualTo("Vehicle with ID 99 was not found."));
        }

        [TestCase(4999, false)]
        [TestCase(5000, true)]
        [TestCase(6000, true)]
        public void RecordVehicleMileage_ShouldValidateMileageBoundary(
            int newMileage,
            bool shouldSucceed)
        {
            // Arrange
            Car vehicle = new Car(
                1, "TN123456", 5000, "Available", 5);

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(1))
                .Returns(vehicle);

            // Act
            if (shouldSucceed)
            {
                Assert.DoesNotThrow(
                    () => _vehicleService.RecordVehicleMileage(1, newMileage));

                Assert.That(vehicle.Mileage, Is.EqualTo(newMileage));

                _vehicleRepositoryMock.Verify(
                    repo => repo.UpdateVehicle(vehicle),
                    Times.Once);
            }
            else
            {
                Assert.Throws<ArgumentException>(
                    () => _vehicleService.RecordVehicleMileage(1, newMileage));

                Assert.That(vehicle.Mileage, Is.EqualTo(5000));

                _vehicleRepositoryMock.Verify(
                    repo => repo.UpdateVehicle(It.IsAny<Vehicle>()),
                    Times.Never);
            }
        }
    }
}
