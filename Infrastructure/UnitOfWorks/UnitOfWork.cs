using Domain.Entities.Guests;
using Domain.Entities.Hotels;
using Domain.Entities.Payments;
using Domain.Entities.Reservations;
using Domain.Entities.Rooms;
using Domain.Seedwork;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        public IHotelRepository Hotels { get; }
        public IRoomRepository Rooms { get; }
        public IReservationRepository Reservations { get; }
        public IPaymentRepository Payments { get; }
        public IGuestRepository Guests { get; }

        public UnitOfWork(ApplicationDbContext context,IHotelRepository hotelRepository,IRoomRepository roomRepository,IReservationRepository reservationRepository,IPaymentRepository paymentRepository,IGuestRepository guestRepository)
        {
            _context = context;
            _transaction = _context.Database.BeginTransaction();
            Hotels = hotelRepository;
            Rooms = roomRepository;
            Reservations = reservationRepository;
            Payments = paymentRepository;
            Guests = guestRepository;
        }

        public Task RollbackAsync()
        {
            return Task.CompletedTask;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task<int> SaveAsyncChanges()
        {
            try
            {
                var result = await _context.SaveChangesAsync();

                if (_transaction is not null)
                {
                    await _transaction.CommitAsync();
                }
                return result;
            }
            catch
            {
                if (_transaction is not null)
                {
                    await _transaction.RollbackAsync();
                }
                throw;
            }
        }
    }
}
