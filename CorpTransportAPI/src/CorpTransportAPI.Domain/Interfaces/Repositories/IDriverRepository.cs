using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Domain.Interfaces.Repositories;

public interface IDriverRepository : IGenericRepository<Driver>
{
    Task<Driver?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Driver>> GetByStatusAsync(DriverStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Driver>> GetAvailableDriversAsync(CancellationToken cancellationToken = default);
}
