using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Rooms
{
    public interface IRoomRepository
    {
        Task<Room> GetByIdAsync(Guid roomId);
        Task<IEnumerable<Room>> GetRoomsByHotelIdAsync(Guid hotelId);
        Task AddAsync(Room room);
        Task UpdateAsync(Room room);
        Task DeleteAsync(Guid roomId);
    }
}
