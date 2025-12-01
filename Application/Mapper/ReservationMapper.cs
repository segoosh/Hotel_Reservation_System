using Application.DTOs.PaymentDtos;
using Application.DTOs.ReservationDtos;
using Domain.Entities.DateRanges;
using Domain.Entities.Guests;
using Domain.Entities.Reservations;
using Domain.Entities.Rooms;

namespace Application.Mapper
{
    public static class ReservationMapper
    {
        public static Reservation ToEntity(this ReservationCreateDto dto, Guest guest, Room room)
        {
            DateRange dr = new DateRange(dto.StartDate, dto.EndDate);
            return new Reservation(guest, room, dr);
        }

        public static ReservationDto ToDto(this Reservation reservation)
        {
            return new ReservationDto
            {
                Id = reservation.Id,
                GuestId = reservation.Guest?.Id ?? Guid.Empty,
                GuestName = reservation.Guest?.Name,
                RoomId = reservation.Room?.Id ?? Guid.Empty,
                RoomNumber = reservation.Room?.RoomNumber,
                StartDate = reservation.StartDate ,
                EndDate = reservation.EndDate ,
                TotalPrice = reservation.TotalPrice,
                Status = reservation.Status.ToString()
            };
        }
    }
}
