using Application.DTOs.ReservationDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IReservationService
    {
        Task<ReservationDto> GetReservationByIdAsync(Guid id);
        Task<IEnumerable<ReservationDto>> GetReservationsByGuestAsync(Guid guestId);
        Task<Guid> CreateReservationAsync(ReservationCreateDto dto);
        Task CancelReservationAsync(Guid id);
    }
}
