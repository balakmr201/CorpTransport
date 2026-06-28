using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Domain.Interfaces.Repositories;

public interface IVehicleRepository : IGenericRepository<Vehicle>
{
    Task<Vehicle?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Vehicle>> GetByStatusAsync(VehicleStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Vehicle>> GetAvailableVehiclesAsync(int requiredCapacity, CancellationToken cancellationToken = default);
}
