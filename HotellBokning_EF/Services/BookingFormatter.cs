using HotellBokning_EF.Data.Entities;

namespace HotellBokning_EF.Services
{
    public static class BookingFormatter
    {
        public static string ToListText(Booking booking)
        {
            string status = "";

            if (booking.IsCancelled)
                status = " (ANNULERAD)";
            else if (booking.Invoice?.IsPaid == true)
                status = " (BETALD)";

            return $"{booking.Room?.RoomName} - {booking.Customer?.CustomerName} - " +
                   $"Bokningsdag {booking.BookingDate:yyyy/MM/dd} - " +
                   $"({booking.CheckInDate:yyyy/MM/dd}–{booking.CheckOutDate:yyyy/MM/dd})" +
                   status;
        }
    }
}
