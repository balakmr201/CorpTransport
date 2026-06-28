using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Domain.Interfaces.Repositories;

public interface ITripRepository : IGenericRepository<Trip>
{
    Task<IReadOnlyList<Trip>> GetByStatusAsync(TripStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Trip>> GetByDriverAsync(Guid driverId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Trip>> GetByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken = default);
    Task<Trip?> GetWithDetailsAsync(Guid tripId, CancellationToken cancellationToken = default);
}
