using HotellBokning_EF.Services;
using System.ComponentModel.DataAnnotations;

namespace HotellBokning_EF.Data.Entities
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required]
        public int CustomerID { get; set; }
        public Customer Customer { get; set; }

        [Required]
        public int RoomID { get; set; }
        public Room Room { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Required]
        public int NumberOfGuests { get; set; }

        public Invoice? Invoice { get; set; }
        public bool IsCancelled { get; set; }

        public string BookingInfo => BookingFormatter.ToListText(this);
    }
}
