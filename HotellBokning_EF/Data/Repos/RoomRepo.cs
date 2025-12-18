using HotellBokning_EF.Data.Entities;
using HotellBokning_EF.Services;
using Microsoft.EntityFrameworkCore;

namespace HotellBokning_EF.Data.Repos
{
    public class RoomRepo
    {
        private readonly HotelBookingContext _context;

        public RoomRepo()
        {
            _context = new HotelBookingContext();
        }

        public void Add(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
        }

        public List<Room> GetRooms()
        {
            return _context.Rooms.ToList();
        }

        public Room GetRoom(int id)
        {
            return  _context.Rooms.SingleOrDefault(p => p.RoomID == id);
        }

        public void Delete(int id)
        {
            Room room = GetRoom(id);
            _context.Rooms.Remove(room);
            _context.SaveChanges();
        }

        public List<Room> SearchAvailebleRoom(DateTime checkIn, DateTime checkOut, int? roomId, RoomType? roomType, int? numberOfGuests)
        {
            var rooms = _context
                        .Rooms
                        .Include(r => r.bookings)
                        .Where(r => !r.bookings
                            .Any(b => !b.IsCancelled &&
                                      b.CheckInDate < checkOut &&
                                      checkIn < b.CheckOutDate))
                        .OrderBy(r => r.RoomType)
                        .ThenBy(r => r.RoomName)
                        .ToList();
          
            rooms = RoomLogicHelper.FilterRooms(rooms, numberOfGuests, roomId, roomType).ToList();
            return rooms;
        }
    }
}
