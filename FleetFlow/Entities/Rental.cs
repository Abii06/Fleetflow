
using FleetFlow.Exceptions;
using System;

namespace FleetFlow.Entities
{
    public class Rental
    {
        private int _rentalID;
        private Vehicle _vehicle;
        private Customer _customer;
        private DateOnly _startDate;
        private DateOnly _expectedReturnDate;
        private DateOnly? _actualReturnDate;
        private decimal _dailyRate;

        public Rental()
        {
            _rentalID = 0;
            _vehicle = null!;
            _customer = null!;
            _startDate = DateOnly.FromDateTime(DateTime.Today);
            _expectedReturnDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
            _actualReturnDate = null;
            _dailyRate = 0m;
        }


        public Rental(int rentalID, Vehicle vehicle, Customer customer,
                      DateOnly startDate, DateOnly expectedReturnDate)
        {
            if (expectedReturnDate <= startDate)
                throw new InvalidRentalPeriodException(
                    "Expected return date must be after the start date.");

            RentalID = rentalID;
            Vehicle = vehicle;
            Customer = customer;
            DailyRate = vehicle.CalculateDailyRate();

            _startDate = startDate;
            _expectedReturnDate = expectedReturnDate;
        }


        public int RentalID
        {
            get { return _rentalID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Rental ID cannot be negative.");

                _rentalID = value;
            }
        }

        public Vehicle Vehicle
        {
            get { return _vehicle; }
            set
            {
                _vehicle = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        public Customer Customer
        {
            get { return _customer; }
            set
            {
                _customer = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        public DateOnly StartDate
        {
            get { return _startDate; }
            set
            {
                if (value >= _expectedReturnDate)
                    throw new ArgumentException("Start date must be before expected return date.");

                _startDate = value;
            }
        }

        public DateOnly ExpectedReturnDate
        {
            get { return _expectedReturnDate; }
            set
            {
                if (value <= _startDate)
                    throw new ArgumentException("Expected return date must be after start date.");

                _expectedReturnDate = value;
            }
        }

        public DateOnly? ActualReturnDate
        {
            get { return _actualReturnDate; }
            private set { _actualReturnDate = value; }
        }
        public decimal DailyRate
        {
            get { return _dailyRate; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Daily rate cannot be negative.");

                _dailyRate = value;
            }
        }

        public void CloseRental(DateOnly returnDate)
        {
            if (ActualReturnDate.HasValue)
                throw new InvalidOperationException("Rental is already closed.");

            if (returnDate < StartDate)
                throw new ArgumentException("Return date cannot be before start date.");

            ActualReturnDate = returnDate;
        }

        public bool IsOverdue()
        {
            DateOnly checkDate = ActualReturnDate ??
                DateOnly.FromDateTime(DateTime.Today);

            return checkDate > ExpectedReturnDate;
        }

        public decimal CalculateLateFee()
        {
            DateOnly checkDate = ActualReturnDate ??
                DateOnly.FromDateTime(DateTime.Today);

            int lateDays = Math.Max(0,
                checkDate.DayNumber - ExpectedReturnDate.DayNumber);

            const decimal lateFeePerDay = 500m;

            return lateDays * lateFeePerDay;
        }
    }
}
