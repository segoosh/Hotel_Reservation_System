using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.RoomDtos
{
    public class RoomDto
    {
        public Guid Id { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; } 
    }
}
