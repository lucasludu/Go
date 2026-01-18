using Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepositoryAsync<Driver> DriverRepositoryAsync { get; }
        IRepositoryAsync<DriverDocument> DriverDocumentRepositoryAsync { get; }
        IRepositoryAsync<Vehicle> VehicleRepositoryAsync { get; }
        IRepositoryAsync<Trip> TripRepositoryAsync { get; }
        IRepositoryAsync<TripPoint> TripPointRepositoryAsync { get; }
        IRepositoryAsync<Payment> PaymentRepositoryAsync { get; }
        Task<int> CommitAsync();
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default);
        Task RollbackAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default);
    }
}
