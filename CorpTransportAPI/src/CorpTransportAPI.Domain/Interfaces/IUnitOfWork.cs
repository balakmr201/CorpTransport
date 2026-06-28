using CorpTransportAPI.Domain.Interfaces.Repositories;

namespace CorpTransportAPI.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IVehicleRepository Vehicles { get; }
    IDriverRepository Drivers { get; }
    ITripRepository Trips { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
