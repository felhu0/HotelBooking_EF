using HotellBokning_EF.Data.Entities;
using HotellBokning_EF.Data.Repos;
using HotellBokning_EF.Services;

namespace HotellBokning_EF
{
    public partial class FormHotelBooking : Form
    {
        private BookingRepo bookingRepo;
        private CustomerRepo customerRepo;
        private RoomRepo roomRepo;
        private int? preselectedRoomId;
        private DateTime? preselectedCheckIn;
        private DateTime? preselectedCheckOut;
        private readonly BookingService _bookingService = new();
        public FormHotelBooking(int? roomId = null, DateTime? checkIn = null, DateTime? checkOut = null)
        {
            InitializeComponent();
            bookingRepo = new BookingRepo();
            customerRepo = new CustomerRepo();
            roomRepo = new RoomRepo();
            preselectedRoomId = roomId;
            preselectedCheckIn = checkIn;
            preselectedCheckOut = checkOut;
            FillList();
        }
        private void FormHotelBooking_Load(object sender, EventArgs e)
        {
            _bookingService.CancelOverdueBookings();
            comboBoxCustomerName.DisplayMember = "CustomerName";
            comboBoxCustomerName.ValueMember = "CustomerID";
            comboBoxCustomerName.DataSource = customerRepo.GetCustomers();

            comboBoxRoomName.DisplayMember = "RoomName";
            comboBoxRoomName.ValueMember = "RoomID";
            comboBoxRoomName.DataSource = roomRepo.GetRooms();

            if (preselectedRoomId.HasValue)          
                comboBoxRoomName.SelectedValue = preselectedRoomId.Value;
            if (preselectedCheckIn.HasValue)
                dateTimePickerCheckIn.Value = preselectedCheckIn.Value;
            if (preselectedCheckOut.HasValue)
                dateTimePickerCheckOut.Value = preselectedCheckOut.Value;
        }
        private void FillList()
        {
            listBoxBooking.SelectedIndexChanged -= listBoxBooking_SelectedIndexChanged;
            bookingRepo = new BookingRepo();
            listBoxBooking.DataSource = null;
            listBoxBooking.DisplayMember = "BookingInfo";
            listBoxBooking.ValueMember = "BookingID";
            listBoxBooking.DataSource = bookingRepo.GetBookings();
            listBoxBooking.SelectedIndexChanged += listBoxBooking_SelectedIndexChanged;
        }

        private void listBoxBooking_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxBooking.SelectedValue is int bookingId)
            {
                var booking = bookingRepo.GetBooking(bookingId);

                if (booking != null)
                {
                    comboBoxCustomerName.SelectedValue = booking.CustomerID;
                    comboBoxRoomName.SelectedValue = booking.RoomID;
                    dateTimePickerCheckIn.Value = booking.CheckInDate;
                    dateTimePickerCheckOut.Value = booking.CheckOutDate;
                    numericUpDownGuests.Value = booking.NumberOfGuests;
                }
            }
        }
        private void buttonBook_Click(object sender, EventArgs e)
        {
            _bookingService.CancelOverdueBookings();
            int customerId = (int)comboBoxCustomerName.SelectedValue;
            int roomId = (int)comboBoxRoomName.SelectedValue;
            DateTime checkIn = dateTimePickerCheckIn.Value.Date;
            DateTime checkOut = dateTimePickerCheckOut.Value.Date;

            if (!bookingRepo.IsRoomAvailable(roomId, checkIn, checkOut))
            {
                MessageBox.Show("Rummet är redan bokat under den här perioden.");
                return;
            }
            var booking = new Booking
            {
                CustomerID = customerId,
                RoomID = roomId,
                BookingDate = DateTime.Now,
                CheckInDate = dateTimePickerCheckIn.Value.Date,
                CheckOutDate = dateTimePickerCheckOut.Value.Date,
                NumberOfGuests = (int)numericUpDownGuests.Value,
                IsCancelled = false
            };

            _bookingService.CreateBooking(booking);
            FillList();
        }
        private void comboBoxRoomName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRoomName.SelectedValue is int roomId)
            {
                var room = roomRepo.GetRoom(roomId);
                RoomLogicHelper.ApplyRoomLimits(room, numericUpDownGuests, numericUpDownBeds);
            }
        }
        private void buttonBookingRemove_Click(object sender, EventArgs e)
        {
            int roomID = int.Parse(listBoxBooking.SelectedValue.ToString());
            bookingRepo.Delete(roomID);
            FillList();
        }
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            _bookingService.CancelOverdueBookings();
            int BookingId = (int)listBoxBooking.SelectedValue;
            var invoice = new InvoiceRepo().GetInvoiceByBookingId(BookingId);
            var booking = bookingRepo.GetBooking(BookingId);

            if (booking.IsCancelled)
            {
                MessageBox.Show("Du kan inte uppdatera en annullerad bokning.");
                return;
            }
            if (invoice.IsPaid)
            {
                MessageBox.Show("Betalningen är redan registrerad och kan inte uppdateras.");
                return;
            }

            int roomId = (int)comboBoxRoomName.SelectedValue;
            booking.RoomID = roomId;
            booking.CheckInDate = dateTimePickerCheckIn.Value.Date;
            booking.CheckOutDate = dateTimePickerCheckOut.Value.Date;
            booking.NumberOfGuests = (int)numericUpDownGuests.Value;
            bookingRepo.Update(booking);
            FillList();
        }
        private void buttonRegisterPayment_Click(object sender, EventArgs e)
        {
            if (listBoxBooking.SelectedValue is not int bookingId)
                return;

            var result = _bookingService.TryRegisterPayment(bookingId);

            if (!result.Success)
            {
                MessageBox.Show(result.ErrorMessage);
                return;
            }
            MessageBox.Show("Betalning registrerad.");
            FillList();
        }
        private void buttonCancelBooking_Click(object sender, EventArgs e)
        {
            if (listBoxBooking.SelectedValue is not int bookingId)
                return;

            var result = _bookingService.TryCancelBooking(bookingId);

            if (!result.Success)
            {
                MessageBox.Show(result.ErrorMessage);
                return;
            }
            MessageBox.Show("Bokningen har annullerats.");
            FillList();
        }
    }
}
