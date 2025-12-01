using Domain.Entities.Emails;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.GuestDtos
{
    public class GuestCreateDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
