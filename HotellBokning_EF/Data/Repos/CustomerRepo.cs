using HotellBokning_EF.Data.Entities;

namespace HotellBokning_EF.Data.Repos
{
    public class CustomerRepo
    {
        private readonly HotelBookingContext _context;

        public CustomerRepo()
        {
            _context = new HotelBookingContext();
        }

        public List<Customer> GetCustomers()
        {
            return _context.Customers.ToList();
        }

        public Customer GetCustomer(int id)
        {
            return _context.Customers.SingleOrDefault(c => c.CustomerID == id);
        }

        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        public void Update(Customer updatedCustomer)
        {
            Customer originalCustomer = GetCustomer(updatedCustomer.CustomerID);

            _context.Entry(originalCustomer).CurrentValues.SetValues(updatedCustomer);
            _context.SaveChanges();
        }
        public bool HasBookings(int customerId)
        {
            return _context.Bookings.Any(b => b.CustomerID == customerId && !b.IsCancelled);
        }
       
        public void Delete(Customer customer)
        {
            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }
        
    }
}
