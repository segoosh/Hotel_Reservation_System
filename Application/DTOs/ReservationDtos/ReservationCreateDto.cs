using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.ReservationDtos
{
    public class ReservationCreateDto
    {
        public Guid GuestId { get; set; }
        public Guid RoomId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
