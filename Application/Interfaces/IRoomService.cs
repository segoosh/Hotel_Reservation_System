using Application.DTOs.RoomDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IRoomService
    {
        Task<RoomDto> GetRoomByIdAsync(Guid id);
        Task<IEnumerable<RoomDto>> GetRoomsByHotelAsync(Guid hotelId);
        Task<Guid> CreateRoomAsync(RoomCreateDto dto);
        Task UpdateRoomAsync(Guid id, RoomUpdateDto dto);
        Task DeleteRoomAsync(Guid id);
    }
}
