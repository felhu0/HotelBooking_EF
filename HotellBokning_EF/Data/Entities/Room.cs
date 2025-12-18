using System.ComponentModel.DataAnnotations;

namespace HotellBokning_EF.Data.Entities
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }

        public string RoomName { get; set; }

        [Required]
        public RoomType RoomType { get; set; }

        [Range(0, 2)]
        public int ExtraBeds { get; set; }

        [Required]
        public int MaxGuests { get; set; }

        [Required]
        public decimal PricePerNight { get; set; }

        public List<Booking> bookings { get; set; } = new();
    }
}
