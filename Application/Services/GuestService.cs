using Application.DTOs.GuestDtos;
using Application.Interfaces;
using Application.Mapper;
using Domain.Entities.Emails;
using Domain.Entities.Guests;
using Domain.Seedwork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class GuestService : IGuestService
    {
        private readonly IUnitOfWork _uow;

        public GuestService(IUnitOfWork uow) { _uow = uow; }

        public async Task<IEnumerable<GuestDto>> GetAllGuestsAsync()
        {
            var guests = await _uow.Guests.GetAllAsync();
            return guests.Select(g => g.ToDto());
        }

        public async Task<GuestDto> GetGuestByIdAsync(Guid id)
        {
            var guest = await _uow.Guests.GetByIdAsync(id);
            return guest.ToDto();
        }

        public async Task<Guid> CreateGuestAsync(GuestCreateDto dto)
        {
            var guest = dto.ToEntity();
            await _uow.Guests.AddAsync(guest);
            await _uow.SaveAsyncChanges();
            return guest.Id;
        }

        public async Task UpdateGuestAsync(Guid id, GuestUpdateDto dto)
        {
            var guest = await _uow.Guests.GetByIdAsync(id);
            dto.ToEntity(guest);
            await _uow.Guests.UpdateAsync(guest);
            await _uow.SaveAsyncChanges();
        }

        public async Task DeleteGuestAsync(Guid id)
        {
            await _uow.Guests.DeleteAsync(id);
            await _uow.SaveAsyncChanges();
        }
    }
}
