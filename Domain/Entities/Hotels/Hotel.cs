using Domain.Entities.Addresss;
using Domain.Entities.Rooms;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Domain.Entities.Hotels
{
    public class Hotel : BaseEntity
    {
        public string Name { get; private set; }
        //public Address Address { get; private set; }
        public string Street { get; private set; }
        public string City { get; private set; }
        public string State { get; private set; }
        public string Country { get; private set; }
        public string ZipCode { get; private set; }

        public int StarRating { get; private set; }
        public List<Room> Rooms { get; private set; }


        private Hotel()
        {
            Rooms = new List<Room>();
        }
        public Hotel(string name, string street, string city, string state, string country, string zipCode, int starRating)
        {
            Name = name;
            Street = street;
            City = city;
            State = state;
            Country = country;
            ZipCode = zipCode;
            StarRating = starRating;
            Rooms = new List<Room>();
        }

        public void UpdateName(string name) => Name = name;
        public void UpdateStarRating(int rating) => StarRating = rating;
        public void UpdateAddress(string street, string city, string state, string country, string zipCode)
        {
            Street = street;
            City = city;
            State = state;
            Country = country;
            ZipCode = zipCode;
        }


        public Address GetAddress() => new Address(Street, City, State, Country, ZipCode);
        public void AddRoom(Room room) => Rooms.Add(room);
    }
}
