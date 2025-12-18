using HotellBokning_EF.Data.Entities;
using HotellBokning_EF.Data.Repos;

namespace HotellBokning_EF.Services
{
    public class CustomerService
    {
        private readonly CustomerRepo _customerRepo;

        public CustomerService(CustomerRepo customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public bool TryDeleteCustomer(int id)
        {
            var customer = _customerRepo.GetCustomer(id);
            if (customer == null) return false;

            if (_customerRepo.HasBookings(id))
            {
                return false;
            }
            _customerRepo.Delete(customer);
            return true;
        }

        public bool TryCreateCustomer(string name, string email, string phoneNumber)
        {
            
            if (string.IsNullOrWhiteSpace(name))
                return false;

            bool exists = _customerRepo
                .GetCustomers()
                .Any(c => c.CustomerName.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return false;

            var customer = new Customer
            {
                CustomerName = name,
                Email = email,
                PhoneNumber = phoneNumber
            };

            _customerRepo.AddCustomer(customer);
            return true;
        }

    }
}
