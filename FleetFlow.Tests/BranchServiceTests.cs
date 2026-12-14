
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
    public class BranchServiceTests
    {
        private Mock<IBranchRepository> _branchRepositoryMock = null!;
        private Mock<IVehicleRepository> _vehicleRepositoryMock = null!;
        private BranchService _branchService = null!;

        [SetUp]
        public void Setup()
        {
            _branchRepositoryMock = new Mock<IBranchRepository>();
            _vehicleRepositoryMock = new Mock<IVehicleRepository>();

            _branchService = new BranchService(
                _branchRepositoryMock.Object,
                _vehicleRepositoryMock.Object);
        }

        [Test]
        public void TransferVehicle_ShouldThrowBranchTransferException_WhenVehicleHasOpenRental()
        {
            // Arrange
            Branch sourceBranch = new Branch
            {
                BranchID = 1,
                BranchName = "Main Branch",
                City = "Coimbatore"
            };

            Branch destinationBranch = new Branch
            {
                BranchID = 2,
                BranchName = "City Branch",
                City = "Chennai"
            };

            Car vehicle = new Car(
                1, "TN123456", 5000, "Rented", 5);

            vehicle.AssignToBranch(1);

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(1))
                .Returns(vehicle);

            _branchRepositoryMock
                .Setup(repo => repo.GetBranchById(1))
                .Returns(sourceBranch);

            _branchRepositoryMock
                .Setup(repo => repo.GetBranchById(2))
                .Returns(destinationBranch);

            // Act & Assert
            BranchTransferException exception =
                Assert.Throws<BranchTransferException>(
                    () => _branchService.TransferVehicle(1, 2))!;

            Assert.That(
                exception.Message,
                Is.EqualTo(
                    "Cannot transfer a vehicle while it has an open rental."));

            // Verify original branch remains unchanged
            Assert.That(vehicle.BranchID, Is.EqualTo(1));

            // Verify vehicle was not updated
            _vehicleRepositoryMock.Verify(
                repo => repo.UpdateVehicle(It.IsAny<Vehicle>()),
                Times.Never);
        }

        [Test]
        public void TransferVehicle_ShouldUpdateBranch_WhenVehicleIsAvailable()
        {
            // Arrange
            Branch sourceBranch = new Branch
            {
                BranchID = 1,
                BranchName = "Main Branch",
                City = "Coimbatore"
            };

            Branch destinationBranch = new Branch
            {
                BranchID = 2,
                BranchName = "City Branch",
                City = "Chennai"
            };

            Car vehicle = new Car(
                1, "TN123456", 5000, "Available", 5);

            vehicle.AssignToBranch(1);

            _vehicleRepositoryMock
                .Setup(repo => repo.GetVehicleById(1))
                .Returns(vehicle);

            _branchRepositoryMock
                .Setup(repo => repo.GetBranchById(1))
                .Returns(sourceBranch);

            _branchRepositoryMock
                .Setup(repo => repo.GetBranchById(2))
                .Returns(destinationBranch);

            // Act
            _branchService.TransferVehicle(1, 2);

            // Assert
            Assert.That(vehicle.BranchID, Is.EqualTo(2));

            _vehicleRepositoryMock.Verify(
                repo => repo.UpdateVehicle(vehicle),
                Times.Once);
        }
    }
}
