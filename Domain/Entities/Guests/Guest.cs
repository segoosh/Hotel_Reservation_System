using Domain.Entities.Emails;
using Domain.Entities.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Guests
{
    public class Guest : BaseEntity
    {
        public string Name { get; private set; }
        public string EmailValue { get; private set; }
        public string PhoneNumber { get; private set; }
        public List<Reservation> Reservations { get; private set; }

        private Guest()
        {
            Reservations = new List<Reservation>();
        }
        public Guest(string name, Email email, string phoneNumber)
        {
            Name = name;
            EmailValue = email.Value;
            PhoneNumber = phoneNumber;
            Reservations = new List<Reservation>();
        }

        public void UpdateName(string name) => Name = name;
        public void UpdateEmail(Email email) => EmailValue = email.Value;
        public void UpdatePhone(string phone) => PhoneNumber = phone;
        public Email GetEmail() => new Email(EmailValue);
    }
}
