using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Payments
{
    public interface IPaymentRepository
    {
        Task<Payment> GetByIdAsync(Guid paymentId);
        Task<IEnumerable<Payment>> GetPaymentsByReservationIdAsync(Guid reservationId);
        Task AddAsync(Payment payment);
        Task UpdateAsync(Payment payment);
        Task DeleteAsync(Guid paymentId);
    }
}
