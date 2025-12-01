using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.AddressDtos
{
    public class AddressDto
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
    }
}
