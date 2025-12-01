using Application.DTOs.HotelDtos;
using Application.DTOs.RoomDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IHotelService
    {
        Task<HotelDto> GetHotelByIdAsync(Guid id);
        Task<IEnumerable<HotelDto>> GetAllHotelsAsync();
        Task<Guid> CreateHotelAsync(HotelCreateDto dto);
        Task UpdateHotelAsync(Guid id, HotelUpdateDto dto);
        Task DeleteHotelAsync(Guid id);
    }
}
