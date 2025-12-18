using System.ComponentModel.DataAnnotations;

namespace HotellBokning_EF.Data.Entities
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        [Required]
        [StringLength(50)]
        public string CustomerName { get; set; }

        [StringLength(50)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? PhoneNumber { get; set; }

        public List<Booking> Bookings { get; set; } = new();
    }
}
