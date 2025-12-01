using Domain.Enumerations.RoomTypes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.RoomDtos
{
    public class RoomCreateDto
    {
        public Guid HotelId { get; set; }
        public string RoomNumber { get; set; }
        public RoomType Type { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
    }
}
