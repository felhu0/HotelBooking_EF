using HotellBokning_EF.Data.Entities;
using HotellBokning_EF.Data.Repos;

namespace HotellBokning_EF.Services
{
    public class BookingService
    {
        private readonly BookingRepo _bookingRepo = new();
        private readonly InvoiceRepo _invoiceRepo = new();
        private readonly RoomRepo _roomRepo = new();

        public void CreateBooking(Booking booking)
        {
            if (booking.BookingDate == default)
                booking.BookingDate = DateTime.Now;

            _bookingRepo.AddBooking(booking);

            var room = _roomRepo.GetRoom(booking.RoomID)
                ?? throw new Exception("Room not found");

            int nights = (booking.CheckOutDate - booking.CheckInDate).Days;
            decimal amount = room.PricePerNight * nights;

            var inovice = new Invoice
            {
                BookingID = booking.BookingID,
                Amount = amount,
                PaidDate = null
            };
            _invoiceRepo.Add(inovice);
        }

        public BookingResult TryRegisterPayment(int bookingId)
        {
            CancelOverdueBookings();

            var booking = _bookingRepo.GetBooking(bookingId);
            if (booking == null)
                return BookingResult.Fail("Bokningen hittades inte.");

            if (booking.IsCancelled)
                return BookingResult.Fail("Kan inte registrera betalning på en annullerad bokning.");

            var invoice = _invoiceRepo.GetInvoiceByBookingId(bookingId);
            if (invoice == null)
                return BookingResult.Fail("Ingen faktura hittades för bokningen.");

            if (invoice.IsPaid)
                return BookingResult.Fail("Betalningen är redan registrerad.");

            invoice.PaidDate = DateTime.Now;
            _invoiceRepo.Update(invoice);

            return BookingResult.Ok();
        }

        public void CancelOverdueBookings()
        {
            var overdueBookings = _bookingRepo.GetBookings()
                .Where(b =>
                    !b.IsCancelled &&   
                    b.Invoice != null &&
                    b.Invoice.PaidDate == null &&  
                    b.BookingDate.AddDays(10) < DateTime.Today)  
                .ToList();
            foreach (var booking in overdueBookings)
            {
                booking.IsCancelled = true;
                _bookingRepo.Update(booking);
            }
        }

        public BookingResult TryCancelBooking(int bookingId)
        {
            var booking = _bookingRepo.GetBooking(bookingId);
            if (booking == null)
                return BookingResult.Fail("Bokningen hittades inte.");

            if (booking.IsCancelled)
                return BookingResult.Fail("Bokningen är redan annullerad.");

            var invoice = _invoiceRepo.GetInvoiceByBookingId(bookingId);
            if (invoice != null && invoice.IsPaid)
                return BookingResult.Fail("En betald bokning kan inte avbokas.");

            booking.IsCancelled = true;
            _bookingRepo.Update(booking);

            return BookingResult.Ok();
        }

    }
}
