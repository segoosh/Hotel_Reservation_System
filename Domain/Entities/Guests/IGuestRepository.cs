using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Guests
{
    public interface IGuestRepository
    {
        Task<Guest> GetByIdAsync(Guid guestId);
        Task<IEnumerable<Guest>> GetAllAsync();
        Task AddAsync(Guest guest);
        Task UpdateAsync(Guest guest);
        Task DeleteAsync(Guid guestId);
    }
}