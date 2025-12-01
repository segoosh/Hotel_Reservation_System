using Domain.Entities.Guests;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private readonly ApplicationDbContext _context;

        public GuestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guest> GetByIdAsync(Guid id)
        {
            return await _context.Guests.FindAsync(id);
        }

        public async Task<IEnumerable<Guest>> GetAllAsync()
        {
            return await _context.Guests.ToListAsync();
        }

        public async Task AddAsync(Guest guest)
        {
            await _context.Guests.AddAsync(guest);
        }

        public async Task UpdateAsync(Guest guest)
        {
            _context.Guests.Update(guest);
        }

        public async Task DeleteAsync(Guid id)
        {
            Guest guest = await GetByIdAsync(id);
            if (guest != null)
            {
                _context.Guests.Remove(guest);
            } 
        }
    }
}
