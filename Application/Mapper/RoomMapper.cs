using Application.DTOs.RoomDtos;
using Domain.Entities.Rooms;
using Domain.Enumerations.RoomTypes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mapper
{
    public static class RoomMapper
    {
        public static Room ToEntity(this RoomCreateDto dto)
        {
            return new Room(dto.RoomNumber, (RoomType)dto.Type, dto.Price, dto.Capacity);
        }

        public static Room ToEntity(this RoomUpdateDto dto, Room existing)
        {
            existing.UpdateRoom(dto.RoomNumber, (RoomType)dto.Type, dto.Price, dto.Capacity);
            return existing;
        }

        public static RoomDto ToDto(this Room room)
        {
            return new RoomDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Type = room.Type.ToString(),
                Price = room.Price,
                Capacity = room.Capacity,
                Status = room.Status.ToString()
            };
        }
    }
}
