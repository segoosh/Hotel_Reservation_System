using Application.DTOs.HotelDtos;
using Application.Interfaces;
using Application.Mapper;
using Domain.Entities.Addresss;
using Domain.Entities.Hotels;
using Domain.Seedwork;


namespace Application.Services
{
    public class HotelService : IHotelService
    {
        private readonly IUnitOfWork _uow;
        public HotelService(IUnitOfWork uow) { _uow = uow; }

        public async Task<IEnumerable<HotelDto>> GetAllHotelsAsync()
        {
            var hotels = await _uow.Hotels.GetAllAsync();
            return hotels.Select(h => h.ToDto());
        }

        public async Task<HotelDto> GetHotelByIdAsync(Guid id)
        {
            var hotel = await _uow.Hotels.GetByIdAsync(id);
            return hotel.ToDto();
        }

        public async Task<Guid> CreateHotelAsync(HotelCreateDto dto)
        {
            var hotel = dto.ToEntity();
            await _uow.Hotels.AddAsync(hotel);
            await _uow.SaveAsyncChanges();
            return hotel.Id;
        }

        public async Task UpdateHotelAsync(Guid id, HotelUpdateDto dto)
        {
            var hotel = await _uow.Hotels.GetByIdAsync(id);
            dto.ToEntity(hotel);
            await _uow.Hotels.UpdateAsync(hotel);
            await _uow.SaveAsyncChanges();
        }

        public async Task DeleteHotelAsync(Guid id)
        {
            await _uow.Hotels.DeleteAsync(id);
            await _uow.SaveAsyncChanges();
        }
    }
}


