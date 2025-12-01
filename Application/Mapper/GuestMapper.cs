using Application.DTOs.GuestDtos;
using Domain.Entities.Emails;
using Domain.Entities.Guests;

namespace Application.Mapper
{
    public static class GuestMapper
    {
        public static Guest ToEntity(this GuestCreateDto dto)
        {
            return new Guest(dto.Name, new Email(dto.Email), dto.PhoneNumber);
        }

        public static Guest ToEntity(this GuestUpdateDto dto, Guest existing)
        {
            existing.UpdateName(dto.Name);
            if (!string.IsNullOrWhiteSpace(dto.Email)) existing.UpdateEmail(new Email(dto.Email));
            existing.UpdatePhone(dto.PhoneNumber);
            return existing;
        }

        public static GuestDto ToDto(this Guest guest)
        {
            return new GuestDto
            {
                Id = guest.Id,
                Name = guest.Name,
                Email = guest.EmailValue,
                PhoneNumber = guest.PhoneNumber
            };
        }
    }
}
