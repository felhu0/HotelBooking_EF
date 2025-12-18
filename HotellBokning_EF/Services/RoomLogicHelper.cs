using HotellBokning_EF.Data.Entities;

namespace HotellBokning_EF.Services;
public static class RoomLogicHelper
{ 
    public static void ApplyRoomLimits(Room room, NumericUpDown guestsControl, NumericUpDown bedsControl)
    {
        if (room == null)
            return;

        bedsControl.Minimum = 0;
        bedsControl.Maximum = room.ExtraBeds;
        if (bedsControl.Value > bedsControl.Maximum)
            bedsControl.Value = bedsControl.Maximum;

        guestsControl.Minimum = 1;
        guestsControl.Maximum = room.MaxGuests;
        if (guestsControl.Value > guestsControl.Maximum)
            guestsControl.Value = guestsControl.Maximum;
    }

    public static IEnumerable<Room> FilterRooms(IEnumerable<Room> rooms, int? numberOfGuests, int? roomId, RoomType? roomType)
    {
        if (numberOfGuests.HasValue)
        {
            rooms = rooms
                .Where(r => r.MaxGuests >= numberOfGuests.Value)
                .ToList();
        }
        if (roomId.HasValue)
        {
            rooms = rooms.Where(r => r.RoomID == roomId.Value).ToList();
        }
        if (roomType.HasValue)
        {
            rooms = rooms.Where(r => r.RoomType == roomType.Value).ToList();
        }
        return rooms;
    }
          
}
