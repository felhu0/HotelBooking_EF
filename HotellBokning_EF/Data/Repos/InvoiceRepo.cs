using HotellBokning_EF.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotellBokning_EF.Data.Repos
{
    public class InvoiceRepo
    {
        private readonly HotelBookingContext _context;

        public InvoiceRepo()
        {
            _context = new HotelBookingContext();
        }

        public void Add(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            _context.SaveChanges();
        }
        public List<Invoice> GetInvoices()
        {
            return _context.Invoices
                    .Include(i => i.Booking)
                    .ToList();
        }

        public Invoice GetInvoice(int id)
        {
            return _context.Invoices
                    .Include(i => i.Booking)
                    .SingleOrDefault(I => I.InvoiceID == id);
        }

        public void Update(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
            _context.SaveChanges();
        }

        public Invoice? GetInvoiceByBookingId(int bookingId)
        {
            return _context.Invoices
                .Include(i => i.Booking)
                .SingleOrDefault(i => i.BookingID == bookingId);
        }
    }
}
