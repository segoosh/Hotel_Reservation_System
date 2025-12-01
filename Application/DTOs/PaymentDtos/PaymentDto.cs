using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.PaymentDtos
{
    public class PaymentDto
    {
        public Guid Id { get; set; } 
        public decimal Amount { get; set; } 
        public string PaymentMethod { get; set; } 
        public string Status { get; set; } 
        public Guid ReservationId { get; set; } 
    }
}
