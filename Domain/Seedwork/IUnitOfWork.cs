using Domain.Entities.Guests;
using Domain.Entities.Hotels;
using Domain.Entities.Payments;
using Domain.Entities.Reservations;
using Domain.Entities.Rooms;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Seedwork
{
    public interface IUnitOfWork
    {
        IHotelRepository Hotels { get; }
        IRoomRepository Rooms { get; }
        IReservationRepository Reservations { get; }
        IPaymentRepository Payments { get; }
        IGuestRepository Guests { get; }



        Task RollbackAsync();
        Task<int> SaveAsyncChanges();
        Task BeginTransactionAsync();
    }
}
