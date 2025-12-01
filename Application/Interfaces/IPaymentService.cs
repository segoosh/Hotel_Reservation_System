using Application.DTOs.PaymentDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentDto> GetPaymentByIdAsync(Guid id);
        Task<IEnumerable<PaymentDto>> GetPaymentsByReservationAsync(Guid reservationId);
        Task<Guid> CreatePaymentAsync(PaymentCreateDto dto);
        Task CompletePaymentAsync(Guid id);
    }
}
