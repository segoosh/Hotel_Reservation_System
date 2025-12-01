using Application.DTOs.ReservationDtos;
using Application.Interfaces;
using Application.Mapper;
using Domain.Entities.DateRanges;
using Domain.Entities.Reservations;
using Domain.Seedwork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IUnitOfWork _uow;
        public ReservationService(IUnitOfWork uow) { _uow = uow; }

        public async Task<ReservationDto> GetReservationByIdAsync(Guid id)
        {
            var r = await _uow.Reservations.GetByIdAsync(id);
            return r.ToDto();
        }

        public async Task<IEnumerable<ReservationDto>> GetReservationsByGuestAsync(Guid guestId)
        {
            var items = await _uow.Reservations.GetReservationsByGuestIdAsync(guestId);
            return items.Select(i => i.ToDto());
        }

        public async Task<Guid> CreateReservationAsync(ReservationCreateDto dto)
        {
            var guest = await _uow.Guests.GetByIdAsync(dto.GuestId);
            var room = await _uow.Rooms.GetByIdAsync(dto.RoomId);

            var reservation = dto.ToEntity(guest, room);
            await _uow.Reservations.AddAsync(reservation);
            await _uow.SaveAsyncChanges();
            return reservation.Id;
        }

        public async Task CancelReservationAsync(Guid id)
        {
            var r = await _uow.Reservations.GetByIdAsync(id);
            r.Cancel();
            await _uow.Reservations.UpdateAsync(r);
            await _uow.SaveAsyncChanges();
        }
    }
}
