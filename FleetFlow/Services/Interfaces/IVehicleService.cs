
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.Services.Interfaces
{
    public interface IVehicleService
    {
        Vehicle GetVehicleById(int vehicleId);

        List<Vehicle> GetAllVehicles();

        void AddVehicle(Vehicle vehicleData);

        void UpdateVehicle(Vehicle vehicleData);

        void DeleteVehicle(int vehicleId);

        void MarkVehicleUnavailable(int vehicleId);

        void RecordVehicleMileage(int vehicleId, int newMileage);

        decimal CalculateDailyRate(int vehicleId);

    }
}
