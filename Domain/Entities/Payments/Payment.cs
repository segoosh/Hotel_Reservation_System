using Domain.Entities.Reservations;
using Domain.Enumerations.PaymentStatuss;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Payments
{
    public class Payment : BaseEntity
    {
        public decimal Amount { get; private set; }
        public string PaymentMethod { get; private set; } 
        public PaymentStatus Status { get; private set; }
        public Reservation Reservation { get; private set; }
        public Guid ReservationId { get; set; }


        private Payment() { }
        public Payment(decimal amount, string paymentMethod, Reservation reservation)
        {
            Amount = amount;
            PaymentMethod = paymentMethod;
            Reservation = reservation;
            ReservationId = reservation.Id;
            Status = PaymentStatus.Pending;
        }

        public void CompletePayment()
        {
            Status = PaymentStatus.Completed;
            Reservation.Confirm();
        }

        public void CancelPayment()
        {
            Status = PaymentStatus.Cancelled;
            Reservation.Cancel();
        }
    }
}
