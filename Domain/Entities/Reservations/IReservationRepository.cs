using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Reservations
{
    public interface IReservationRepository
    {
        Task<Reservation> GetByIdAsync(Guid reservationId);
        Task<IEnumerable<Reservation>> GetReservationsByGuestIdAsync(Guid guestId);
        Task AddAsync(Reservation reservation);
        Task UpdateAsync(Reservation reservation);
        Task DeleteAsync(Guid reservationId);
    }
}
