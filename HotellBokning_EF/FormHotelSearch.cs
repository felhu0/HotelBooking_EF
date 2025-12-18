using HotellBokning_EF.Data.Entities;
using HotellBokning_EF.Data.Repos;
using HotellBokning_EF.Services;

namespace HotellBokning_EF
{
    public partial class FormHotelSearch : Form
    {
        private RoomRepo roomRepo;
        private readonly BookingService _bookingService = new();
        public FormHotelSearch()
        {
            InitializeComponent();
            roomRepo = new RoomRepo();
        }

        private void buttonAddRooms_Click(object sender, EventArgs e)
        {
            FormAddRooms addRoomsForm = new FormAddRooms();
            addRoomsForm.ShowDialog();
        }

        private void buttonBooking_Click(object sender, EventArgs e)
        {
            _bookingService.CancelOverdueBookings();
            DateTime checkIn = dateTimePickerCheckIn.Value.Date;
            DateTime checkOut = dateTimePickerCheckOut.Value.Date;
            if (listBoxRooms.SelectedValue is int selectedRoomId)
            {
                FormHotelBooking formHotelBooking = new FormHotelBooking(selectedRoomId, checkIn, checkOut);
                formHotelBooking.ShowDialog();
            }
            else
            {
                MessageBox.Show("Välj först ett ledigt rum i listan.");
            }
        }

        private void buttonCreateCustomer_Click(object sender, EventArgs e)
        {
            _bookingService.CancelOverdueBookings();
            FormCreateCustomer formCreateCustomer = new FormCreateCustomer();
            formCreateCustomer.ShowDialog();
        }

        private void FormHotelSearch_Load(object sender, EventArgs e)
        {
            var rooms = roomRepo.GetRooms();

            rooms.Insert(0, new Room { RoomID = 0, RoomName = "Alla rum" });
            comboBoxRoomName.DisplayMember = "RoomName";
            comboBoxRoomName.ValueMember = "RoomID";
            comboBoxRoomName.DataSource = rooms;
            comboBoxRoomType.DataSource = Enum.GetValues(typeof(RoomType));

            dateTimePickerCheckIn.MinDate = DateTime.Today;
            dateTimePickerCheckOut.MinDate = DateTime.Today.AddDays(1);

            dateTimePickerCheckIn.Value = DateTime.Today;
            dateTimePickerCheckOut.Value = DateTime.Today.AddDays(1);

            dateTimePickerCheckIn.ValueChanged += (s, e2) =>
            {
                if (dateTimePickerCheckOut.Value <= dateTimePickerCheckIn.Value)
                {
                    dateTimePickerCheckOut.Value = dateTimePickerCheckIn.Value.AddDays(1);
                }
                dateTimePickerCheckOut.MinDate = dateTimePickerCheckIn.Value.AddDays(1);
            };
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            DateTime checkIn = dateTimePickerCheckIn.Value.Date;
            DateTime checkOut = dateTimePickerCheckOut.Value.Date;

            int? selectedRoomId = null;
            if (comboBoxRoomName.SelectedValue is int roomId && roomId != 0)
            {
                selectedRoomId = roomId;
            }

            RoomType? selectedRoomType = null;
            if (comboBoxRoomType.SelectedItem is RoomType roomType)
            {
                selectedRoomType = roomType;
            }

            int numberOfGuests = (int)numericUpDownGuests.Value;
            var availableRooms = roomRepo.SearchAvailebleRoom(checkIn, checkOut, selectedRoomId, selectedRoomType, numberOfGuests);

            if (availableRooms.Count == 0)
            {
                MessageBox.Show("Inga lediga rum hittades för den perioden.");
                listBoxRooms.DataSource = null;
                return;
            }

            listBoxRooms.DisplayMember = "RoomName";
            listBoxRooms.ValueMember = "RoomID";
            listBoxRooms.DataSource = availableRooms;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ShowRoomDetails(Room room)
        {
            if (room == null)
                return;
            labelRoomName.Text = room.RoomName;
            labelRoomType.Text = room.RoomType.ToString();
            labelRoomPrice.Text = $"{room.PricePerNight} kr";
            labelRoomGuests.Text = room.MaxGuests.ToString();
            labelExtraBeds.Text = room.ExtraBeds.ToString();
        }

        private void listBoxRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxRooms.SelectedValue is int roomId)
            {
                var room = roomRepo.GetRoom(roomId);
                ShowRoomDetails(room);
            }
        }
    }
}
