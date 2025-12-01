using Application.DTOs.AddressDtos;
using Application.DTOs.HotelDtos;
using Application.DTOs.RoomDtos;
using Domain.Entities.Hotels;


namespace Application.Mapper
{
    public static class HotelMapper
    {
        public static Hotel ToEntity(this HotelCreateDto dto)
        {
            return new Hotel(
                dto.Name,
                dto.Street,
                dto.City,
                dto.State,
                dto.Country,
                dto.ZipCode,
                dto.StarRating
            );
        }

        public static Hotel ToEntity(this HotelUpdateDto dto, Hotel existing)
        {
            existing.UpdateName(dto.Name);
            existing.UpdateStarRating(dto.StarRating);
            existing.UpdateAddress(dto.Street, dto.City, dto.State, dto.Country, dto.ZipCode);
            return existing;
        }

        public static HotelDto ToDto(this Hotel hotel)
        {
            return new HotelDto
            {
                Id = hotel.Id,
                Name = hotel.Name,
                StarRating = hotel.StarRating,
                Address = new AddressDto
                {
                    Street = hotel.Street,
                    City = hotel.City,
                    State = hotel.State,
                    Country = hotel.Country,
                    ZipCode = hotel.ZipCode
                },
                Rooms = hotel.Rooms?.Select(r => r.ToDto()).ToList() ?? new List<RoomDto>()
            };
        }

    }

}