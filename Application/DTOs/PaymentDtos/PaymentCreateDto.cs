using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.PaymentDtos
{
    public class PaymentCreateDto
    {
        public Guid ReservationId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } 
    }
}
