using Domain.Entities.Rooms;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Room room)
        {
            await _context.Rooms.AddAsync(room);
        }

        public async Task DeleteAsync(Guid roomId)
        {
            Room room = await GetByIdAsync(roomId);
            if (room != null)
            {
                _context.Rooms.Remove(room);
            }
        }
        public Task UpdateAsync(Room room)
        {
            _context.Rooms.Update(room);
            return Task.CompletedTask;
        }

        public async Task<Room> GetByIdAsync(Guid roomId)
        {
            return await _context.Rooms.Include(r => r.Hotel).FirstOrDefaultAsync(r => r.Id == roomId);
        }

        public async Task<IEnumerable<Room>> GetRoomsByHotelIdAsync(Guid hotelId)
        {
            return await _context.Rooms.Include(r => r.Hotel).Where(r => r.Hotel.Id == hotelId).ToListAsync();
        }

    }
}
