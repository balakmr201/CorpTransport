using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Enums;
using CorpTransportAPI.Domain.Interfaces.Repositories;
using CorpTransportAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CorpTransportAPI.Infrastructure.Repositories;

public class TripRepository : GenericRepository<Trip>, ITripRepository
{
    public TripRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Trip>> GetByStatusAsync(TripStatus status, CancellationToken cancellationToken = default)
        => await _dbSet.Where(t => t.Status == status).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Trip>> GetByDriverAsync(Guid driverId, CancellationToken cancellationToken = default)
        => await _dbSet.Where(t => t.DriverId == driverId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Trip>> GetByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken = default)
        => await _dbSet.Where(t => t.VehicleId == vehicleId).ToListAsync(cancellationToken);

    public async Task<Trip?> GetWithDetailsAsync(Guid tripId, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(t => t.Vehicle)
            .Include(t => t.Driver)
            .FirstOrDefaultAsync(t => t.Id == tripId, cancellationToken);
}
