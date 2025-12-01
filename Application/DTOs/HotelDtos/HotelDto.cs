using Application.DTOs.AddressDtos;
using Application.DTOs.RoomDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.HotelDtos
{
    public class HotelDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int StarRating { get; set; }
        public AddressDto Address { get; set; }
        //public string Street { get; set; }
        //public string City { get; set; }
        //public string State { get; set; }
        //public string Country { get; set; }
        //public string ZipCode { get; set; }
        public List<RoomDto> Rooms { get; set; } = new();
    }
}
