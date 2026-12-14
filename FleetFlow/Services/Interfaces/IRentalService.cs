
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.Services.Interfaces
{
    public interface IRentalService
    {
        Rental GetRentalById(int rentalId);

        List<Rental> GetAllRentals();

        void AddRental(Rental rentalData);

        void UpdateRental(Rental rentalData);

        void DeleteRental(int rentalId);

        void CloseRental(int rentalId, DateOnly returnDate);

        bool IsRentalOverdue(int rentalId);

        decimal CalculateLateFee(int rentalId);

    }
}
