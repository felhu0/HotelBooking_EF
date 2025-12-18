using HotellBokning_EF.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotellBokning_EF.Data.Repos
{
    public class BookingRepo
    {
        private readonly HotelBookingContext _context;

        public BookingRepo()
        {
            _context = new HotelBookingContext();
        }

        public void AddBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public Booking GetBooking(int id)
        {
            return _context.Bookings
                    .Include(b => b.Room)
                    .Include(b => b.Customer)
                    .Include(b => b.Invoice)
                    .SingleOrDefault(b => b.BookingID == id);
        }

        public List<Booking> GetBookings()
        {
            return _context.Bookings
                    .Include(b => b.Room)
                    .Include(b => b.Customer)
                    .Include(b => b.Invoice)
                    .ToList();
        }

        public void Update(Booking updatedBooking)
        {
            Booking originalBooking = GetBooking(updatedBooking.BookingID);

            _context.Entry(originalBooking).CurrentValues.SetValues(updatedBooking);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            Booking booking = GetBooking(id);
            _context.Bookings.Remove(booking);
            _context.SaveChanges();
        }

        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            return !_context.Bookings.Any(b =>
                    b.RoomID == roomId &&
                    !b.IsCancelled &&
                    b.CheckInDate < checkOut &&
                    checkIn < b.CheckOutDate);
        }
    }
}
