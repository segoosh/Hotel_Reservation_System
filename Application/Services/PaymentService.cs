using Application.DTOs.PaymentDtos;
using Application.Interfaces;
using Application.Mapper;
using Domain.Entities.Payments;
using Domain.Seedwork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        public PaymentService(IUnitOfWork uow) { _uow = uow; }

        public async Task<PaymentDto> GetPaymentByIdAsync(Guid id)
        {
            var p = await _uow.Payments.GetByIdAsync(id);
            return p.ToDto();
        }

        public async Task<IEnumerable<PaymentDto>> GetPaymentsByReservationAsync(Guid reservationId)
        {
            var items = await _uow.Payments.GetPaymentsByReservationIdAsync(reservationId);
            return items.Select(i => i.ToDto());
        }

        public async Task<Guid> CreatePaymentAsync(PaymentCreateDto dto)
        {
            var reservation = await _uow.Reservations.GetByIdAsync(dto.ReservationId);
            var payment = dto.ToEntity(reservation);
            await _uow.Payments.AddAsync(payment);
            await _uow.SaveAsyncChanges();
            return payment.Id;
        }

        public async Task CompletePaymentAsync(Guid id)
        {
            var p = await _uow.Payments.GetByIdAsync(id);
            p.CompletePayment();
            await _uow.Payments.UpdateAsync(p);
            await _uow.SaveAsyncChanges();
        }
    }
}
