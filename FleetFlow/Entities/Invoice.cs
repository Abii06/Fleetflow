
using System;

namespace FleetFlow.Entities
{
    public class Invoice
    {
        private int _invoiceID;
        private Rental _rental;
        private decimal _totalAmount;
        private decimal _lateFee;
        private DateOnly _issuedDate;

        public Invoice()
        {
            _invoiceID = 0;
            _rental = null!;
            _totalAmount = 0;
            _lateFee = 0;
            _issuedDate = DateOnly.FromDateTime(DateTime.Today);
        }

        public Invoice(int invoiceID, Rental rental,
                       decimal totalAmount, decimal lateFee,
                       DateOnly issuedDate)
        {
            InvoiceID = invoiceID;
            Rental = rental;
            TotalAmount = totalAmount;
            LateFee = lateFee;
            IssuedDate = issuedDate;
        }

        public int InvoiceID
        {
            get { return _invoiceID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invoice ID cannot be negative.");

                _invoiceID = value;
            }
        }

        public Rental Rental
        {
            get { return _rental; }
            set
            {
                _rental = value ??
                    throw new ArgumentNullException(nameof(value));
            }
        }

        public decimal TotalAmount
        {
            get { return _totalAmount; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Total amount cannot be negative.");

                _totalAmount = value;
            }
        }

        public decimal LateFee
        {
            get { return _lateFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Late fee cannot be negative.");

                _lateFee = value;
            }
        }

        public DateOnly IssuedDate
        {
            get { return _issuedDate; }
            set { _issuedDate = value; }
        }
    }
}
