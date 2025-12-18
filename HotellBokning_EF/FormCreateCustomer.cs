using HotellBokning_EF.Data.Repos;
using HotellBokning_EF.Services;

namespace HotellBokning_EF
{
    public partial class FormCreateCustomer : Form
    {
        private CustomerRepo customerRepo;
        private readonly CustomerService customerService = new(new CustomerRepo());
        public FormCreateCustomer()
        {
            InitializeComponent();
            customerRepo = new CustomerRepo();
            FillList();
        }

        private void FillList()
        {
            listBoxCustomers.DisplayMember = "CustomerName";
            listBoxCustomers.ValueMember = "CustomerID";
            listBoxCustomers.DataSource = customerRepo.GetCustomers();
        }
        private void buttonCreateCustomer_Click(object sender, EventArgs e)
        {
            bool created = customerService.TryCreateCustomer(
            textBoxCustomerName.Text,
            textBoxCustomerEmail.Text,
            textBoxCustomerPhone.Text);

            if (!created)
            {
                MessageBox.Show("En kund med detta namn finns redan eller namnet är ogiltigt.");
                return;
            }

            MessageBox.Show("Kund skapad.");
            FillList();
        }

        private void buttonCustomerRemove_Click(object sender, EventArgs e)
        {
            int customerID = (int)listBoxCustomers.SelectedValue;
            bool deleted = customerService.TryDeleteCustomer(customerID);

            if (!deleted)
            {
                MessageBox.Show("Kunden kan inte tas bort eftersom den har bokningar.");
                return;
            }
            FillList();
        }

        private void buttonUpdateCustomer_Click(object sender, EventArgs e)
        {
            int CustomerId = int.Parse(listBoxCustomers.SelectedValue.ToString());
            var customer = customerRepo.GetCustomer(CustomerId);
            if (customer != null)
            {
                customer.CustomerName = textBoxCustomerName.Text;
                customer.Email = textBoxCustomerEmail.Text;
                customer.PhoneNumber = textBoxCustomerPhone.Text;
            }
            customerRepo.Update(customer);
            FillList();
        }

        private void listBoxCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxCustomers.SelectedItems == null)
                return;
            int customerId = (int)listBoxCustomers.SelectedValue;
            var customer = customerRepo.GetCustomer(customerId);
            if(customer != null)
            {
                textBoxCustomerName.Text = customer.CustomerName;
                textBoxCustomerEmail.Text = customer.Email;
                textBoxCustomerPhone.Text = customer.PhoneNumber;
            }
        }
    }
}
