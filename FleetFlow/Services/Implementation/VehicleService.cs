
using System;
using System.Collections.Generic;
using System.Linq;
using FleetFlow.Entities;
using FleetFlow.Exceptions;
using FleetFlow.DAO.Interfaces;
using FleetFlow.Services.Interfaces;

namespace FleetFlow.Services.Implementation
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;

        public VehicleService(IVehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository ??
                throw new ArgumentNullException(nameof(vehicleRepository));
        }

        public Vehicle GetVehicleById(int vehicleId)
        {
            Vehicle? vehicle = _vehicleRepository.GetVehicleById(vehicleId);

            if (vehicle == null)
                throw new VehicleNotFoundException(
                    $"Vehicle with ID {vehicleId} was not found.");

            return vehicle;
        }

        public List<Vehicle> GetAllVehicles()
        {
            return _vehicleRepository.GetAllVehicles();
        }

        public void AddVehicle(Vehicle vehicleData)
        {
            if (vehicleData == null)
                throw new ArgumentNullException(nameof(vehicleData));

            if (vehicleData.VehicleID != 0)
                throw new ArgumentException(
                    "New vehicle must not have an existing Vehicle ID.");

            if (_vehicleRepository.GetAllVehicles()
                .Any(v => v.PlateNumber.Equals(
                    vehicleData.PlateNumber,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Vehicle plate number already exists.");
            }

            _vehicleRepository.AddVehicle(vehicleData);
        }

        public void UpdateVehicle(Vehicle vehicleData)
        {
            if (vehicleData == null)
                throw new ArgumentNullException(nameof(vehicleData));

            GetVehicleById(vehicleData.VehicleID);

            _vehicleRepository.UpdateVehicle(vehicleData);
        }

        public void DeleteVehicle(int vehicleId)
        {
            GetVehicleById(vehicleId);

            _vehicleRepository.DeleteVehicle(vehicleId);
        }

        public void MarkVehicleUnavailable(int vehicleId)
        {
            Vehicle vehicle = GetVehicleById(vehicleId);

            vehicle.MarkUnavailable();

            _vehicleRepository.UpdateVehicle(vehicle);
        }

        public void RecordVehicleMileage(int vehicleId, int newMileage)
        {
            Vehicle vehicle = GetVehicleById(vehicleId);

            vehicle.Mileage = newMileage;

            _vehicleRepository.UpdateVehicle(vehicle);
        }

        public decimal CalculateDailyRate(int vehicleId)
        {
            Vehicle vehicle = GetVehicleById(vehicleId);

            return vehicle.CalculateDailyRate();
        }

        public void DisplayDailyRates(List<Vehicle> vehicles)
        {
            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine($"Vehicle: {vehicle.PlateNumber}");
                Console.WriteLine($"Daily Rate: Rs.{vehicle.CalculateDailyRate()}");
                Console.WriteLine();
            }
        }
    }
}
