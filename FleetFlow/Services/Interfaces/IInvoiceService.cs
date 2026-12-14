
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.Services.Interfaces
{
    public interface IInvoiceService
    {
        Invoice GetInvoiceById(int invoiceId);

        List<Invoice> GetAllInvoices();

        void AddInvoice(Invoice invoiceData);

        void UpdateInvoice(Invoice invoiceData);

        void DeleteInvoice(int invoiceId);

        decimal CalculateInvoiceTotal(int invoiceId);

        void GenerateInvoice(int rentalId);

    }
}
