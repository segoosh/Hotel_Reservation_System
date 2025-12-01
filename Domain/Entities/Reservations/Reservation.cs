using Domain.Entities.DateRanges;
using Domain.Entities.Guests;
using Domain.Entities.Rooms;
using Domain.Enumerations.ReservationStatuss;
using Domain.Enumerations.RoomStatuss;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Reservations
{
    public class Reservation : BaseEntity
    {
        //public DateRange DateRange { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public decimal TotalPrice { get; private set; }
        public ReservationStatus Status { get; private set; }

        public Guid GuestId { get; private set; }
        public Guest Guest { get; private set; }

        public Guid RoomId { get; private set; }
        public Room Room { get; private set; }


        private Reservation() { }
        public Reservation(Guest guest, Room room, DateRange dateRange)
        {
            Guest = guest;
            Room = room;
            GuestId = guest.Id;
            RoomId = room.Id;

            StartDate = dateRange.StartDate;
            EndDate = dateRange.EndDate;

            Status = ReservationStatus.Pending;
            TotalPrice = CalculateTotalPrice(room, dateRange);
        }

        private decimal CalculateTotalPrice(Room room, DateRange dateRange)
        {
            var days = (dateRange.EndDate - dateRange.StartDate).Days;
            return room.Price * days;
        }

        public void Confirm()
        {
            Status = ReservationStatus.Confirmed;
            Room.ChangeStatus(RoomStatus.Booked);
        }

        public void Cancel()
        {
            Status = ReservationStatus.Cancelled;
            Room.ChangeStatus(RoomStatus.Available);
        }

        public DateRange GetDateRange() => new DateRange(StartDate, EndDate);
    }
}
