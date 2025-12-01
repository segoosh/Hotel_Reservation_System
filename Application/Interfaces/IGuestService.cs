using Application.DTOs.GuestDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IGuestService
    {
        Task<GuestDto> GetGuestByIdAsync(Guid id);
        Task<IEnumerable<GuestDto>> GetAllGuestsAsync();
        Task<Guid> CreateGuestAsync(GuestCreateDto dto);
        Task UpdateGuestAsync(Guid id, GuestUpdateDto dto);
        Task DeleteGuestAsync(Guid id);
    }
}
