using Application.DTOs.RoomDtos;
using Application.Interfaces;
using Application.Mapper;
using Domain.Entities.Rooms;
using Domain.Enumerations.RoomStatuss;
using Domain.Seedwork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _uow;
        public RoomService(IUnitOfWork uow) { _uow = uow; }

        public async Task<RoomDto> GetRoomByIdAsync(Guid id)
        {
            var room = await _uow.Rooms.GetByIdAsync(id);
            if (room == null) return null;

            return room.ToDto();
        }

        public async Task<IEnumerable<RoomDto>> GetRoomsByHotelAsync(Guid hotelId)
        {
            var rooms = await _uow.Rooms.GetRoomsByHotelIdAsync(hotelId);
            return rooms.Select(r => r.ToDto());
        }

        public async Task<Guid> CreateRoomAsync(RoomCreateDto dto)
        {

            var hotel = await _uow.Hotels.GetByIdAsync(dto.HotelId);

            var room = new Room(dto.RoomNumber, dto.Type, dto.Price, dto.Capacity);
            room.HotelId = hotel.Id;

            await _uow.Rooms.AddAsync(room);
            await _uow.SaveAsyncChanges();

            return room.Id;
        }

        public async Task UpdateRoomAsync(Guid id, RoomUpdateDto dto)
        {
            var room = await _uow.Rooms.GetByIdAsync(id);

            var hotel = await _uow.Hotels.GetByIdAsync(dto.HotelId);

            room.UpdateRoom(dto.RoomNumber, dto.Type, dto.Price, dto.Capacity);
            room.HotelId = hotel.Id;

            await _uow.SaveAsyncChanges();
        }

        public async Task DeleteRoomAsync(Guid id)
        {
            var room = await _uow.Rooms.GetByIdAsync(id);

            await _uow.Rooms.DeleteAsync(id);
            await _uow.SaveAsyncChanges();
        }
    }
}
