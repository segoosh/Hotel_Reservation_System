using Domain.Entities.Hotels;
using Domain.Enumerations.RoomStatuss;
using Domain.Enumerations.RoomTypes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Rooms
{
    public class Room : BaseEntity
    {
        public string RoomNumber { get; private set; }
        public RoomType Type { get; private set; }
        public decimal Price { get; private set; }
        public int Capacity { get; private set; }
        public RoomStatus Status { get; private set; }
        public Hotel Hotel { get; private set; }
        public Guid HotelId { get; set; }


        private Room() { }
        public Room(string roomNumber, RoomType type, decimal price, int capacity)
        {
            RoomNumber = roomNumber;
            Type = type;
            Price = price;
            Capacity = capacity;
            Status = RoomStatus.Available; 
        }
        public void UpdateRoom(string roomNumber, RoomType type, decimal price, int capacity)
        {
            RoomNumber = roomNumber;
            Type = type;
            Price = price;
            Capacity = capacity;
        }
        public void ChangeStatus(RoomStatus newStatus) => Status = newStatus;
    }
}
