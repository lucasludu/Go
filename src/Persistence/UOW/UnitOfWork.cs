using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Contexts;

namespace Persistence.UOW
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly ApplicationDbContext _context;


        public IRepositoryAsync<Driver> DriverRepositoryAsync { get; }

        public IRepositoryAsync<DriverDocument> DriverDocumentRepositoryAsync { get; }

        public IRepositoryAsync<Vehicle> VehicleRepositoryAsync { get; }
        public IRepositoryAsync<Trip> TripRepositoryAsync { get; }
        public IRepositoryAsync<TripPoint> TripPointRepositoryAsync { get; }
        public IRepositoryAsync<Payment> PaymentRepositoryAsync { get; }

        public UnitOfWork (
                ApplicationDbContext context,
                IRepositoryAsync<Driver> driverRepositoryAsync,
                IRepositoryAsync<DriverDocument> driverDocumentRepositoryAsync,
                IRepositoryAsync<Vehicle> vehicleRepositoryAsync,
                IRepositoryAsync<Trip> tripRepositoryAsync,
                IRepositoryAsync<TripPoint> tripPointRepositoryAsync,
                IRepositoryAsync<Payment> paymentRepositoryAsync
            )
        {
            _context = context;
            DriverRepositoryAsync = driverRepositoryAsync;
            DriverDocumentRepositoryAsync = driverDocumentRepositoryAsync;
            VehicleRepositoryAsync = vehicleRepositoryAsync;
            TripRepositoryAsync = tripRepositoryAsync;
            TripPointRepositoryAsync = tripPointRepositoryAsync;
            PaymentRepositoryAsync = paymentRepositoryAsync;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync(new CancellationToken());
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            // Si hay una transacción vigente, la devolvemos (soporte para transacciones anidadas)
            if (_context.Database.CurrentTransaction != null)
                return _context.Database.CurrentTransaction;

            var strategy = _context.Database.CreateExecutionStrategy();

            // Nota: ExecuteAsync espera un Func que retorne algo. 
            // Crear una transacción "suelta" dentro de una estrategia es complejo porque 
            // la estrategia espera ejecutar un BLOQUE de código completo, no solo devolver el objeto transacción.

            // OPCIÓN RECOMENDADA: Si tienes 'EnableRetryOnFailure', EVITA llamar a BeginTransaction manual
            // y confía en SaveChangesAsync.

            // Si es OBLIGATORIO (ej. TransactionBehavior), usa esto:
            return await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task RollbackAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default)
        {
            await transaction.RollbackAsync(cancellationToken);
        }

        public async Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    await operation();
                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }
    }
}
