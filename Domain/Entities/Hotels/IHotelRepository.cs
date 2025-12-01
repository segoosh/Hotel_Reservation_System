using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Hotels
{
    public interface IHotelRepository
    {
        Task<Hotel> GetByIdAsync(Guid hotelId);
        Task<IEnumerable<Hotel>> GetAllAsync();
        Task AddAsync(Hotel hotel);
        Task UpdateAsync(Hotel hotel);
        Task DeleteAsync(Guid hotelId);
    }
}
