
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.DAO.Interfaces
{
    public interface IInvoiceRepository
    {
        void AddInvoice(Invoice invoice);
        Invoice? GetInvoiceById(int invoiceId);
        List<Invoice> GetAllInvoices();
        void UpdateInvoice(Invoice invoice);
        void DeleteInvoice(int invoiceId);
    }
}
