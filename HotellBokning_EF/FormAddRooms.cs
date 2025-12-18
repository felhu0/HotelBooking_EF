using HotellBokning_EF.Data.Entities;
using HotellBokning_EF.Data.Repos;

namespace HotellBokning_EF
{
    public partial class FormAddRooms : Form
    {
        private RoomRepo roomRepo;
        public FormAddRooms()
        {
            InitializeComponent();
            roomRepo = new RoomRepo();
            FillList();
        }

        private void FillList()
        {
            listBoxRooms.DisplayMember = "RoomName";
            listBoxRooms.ValueMember = "RoomID";
            listBoxRooms.DataSource = roomRepo.GetRooms();
        }

        private void FormAddRooms_Load(object sender, EventArgs e)
        {
            comboBoxRoomType.DataSource = Enum.GetValues(typeof(RoomType));
        }

        private void buttonAddRoom_Click(object sender, EventArgs e)
        {
            Room room = new Room();
            room.RoomName = textBoxRoomName.Text;
            room.RoomType = (RoomType)comboBoxRoomType.SelectedItem;
            room.ExtraBeds = (int)numericUpDownBeds.Value;
            room.MaxGuests = (int)numericUpDownMaxGuests.Value;
            room.PricePerNight = numericUpDownPricePerNight.Value;

            roomRepo.Add(room);
            FillList();
        }

        private void buttonRemoveRoom_Click(object sender, EventArgs e)
        {
            int roomID = int.Parse(listBoxRooms.SelectedValue.ToString());
            roomRepo.Delete(roomID);
            FillList();
        }
    }
}
