using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.HotelDtos
{
    public class HotelCreateDto
    {
        public string Name { get; set; }
        public int StarRating { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
    }
}
