using HotellBokning_EF.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace HotellBokning_EF.Data
{
    public class HotelBookingContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {
            var connString = ConfigurationManager.ConnectionStrings["HotelBookingDB"].ConnectionString;

            optionsBuilder.UseSqlServer(connString);
        }
        public virtual DbSet<Booking> Bookings { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Invoice> Invoices { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
    }
}
