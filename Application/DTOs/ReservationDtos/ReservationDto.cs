using Domain.Enumerations.RoomStatuss;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.ReservationDtos
{
    public class ReservationDto
    {
        public Guid Id { get; set; }
        public Guid GuestId { get; set; }
        public string GuestName { get; set; }
        public Guid RoomId { get; set; }
        public string RoomNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }
}
