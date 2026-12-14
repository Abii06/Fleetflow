
using FleetFlow.Entities;

namespace FleetFlow.DAO.Interfaces
{
    public interface IVehicleRepository
    {
        void AddVehicle(Vehicle vehicle);

        Vehicle? GetVehicleById(int vehicleId);

        List<Vehicle> GetAllVehicles();

        void UpdateVehicle(Vehicle vehicle);

        void DeleteVehicle(int vehicleId);
    }
}
