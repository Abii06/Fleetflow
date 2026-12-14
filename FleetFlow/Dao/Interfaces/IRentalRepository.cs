
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.DAO.Interfaces
{
    public interface IRentalRepository
    {
        void AddRental(Rental rental);
        Rental? GetRentalById(int rentalId);
        List<Rental> GetAllRentals();
        void UpdateRental(Rental rental);
        void DeleteRental(int rentalId);
    }
}
