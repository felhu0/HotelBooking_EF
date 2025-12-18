using System.ComponentModel.DataAnnotations;

namespace HotellBokning_EF.Data.Entities
{
    public class Invoice
    {
        [Key]
        public int InvoiceID { get; set; }

        [Required]
        public int BookingID { get; set; }
        public Booking Booking { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime? PaidDate { get; set; }

        public bool IsPaid => PaidDate.HasValue;
    }
}
