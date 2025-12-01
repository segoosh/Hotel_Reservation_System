using Application.DTOs.PaymentDtos;
using Domain.Entities.Payments;
using Domain.Entities.Reservations;

namespace Application.Mapper
{

    public static class PaymentMapper
    {
        public static Payment ToEntity(this PaymentCreateDto dto, Reservation reservation)
        {
            return new Payment(dto.Amount, dto.PaymentMethod, reservation);
        }

        public static PaymentDto ToDto(this Payment p)
        {
            return new PaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                PaymentMethod = p.PaymentMethod,
                Status = p.Status.ToString(),
                ReservationId = p.Reservation?.Id ?? Guid.Empty
            };
        }
    }
}
