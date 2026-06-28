using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Enums;
using CorpTransportAPI.Domain.Interfaces.Repositories;
using CorpTransportAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CorpTransportAPI.Infrastructure.Repositories;

public class VehicleRepository : GenericRepository<Vehicle>, IVehicleRepository
{
    public VehicleRepository(AppDbContext context) : base(context) { }

    public async Task<Vehicle?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(v => v.RegistrationNumber == registrationNumber, cancellationToken);

    public async Task<IReadOnlyList<Vehicle>> GetByStatusAsync(VehicleStatus status, CancellationToken cancellationToken = default)
        => await _dbSet.Where(v => v.Status == status).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Vehicle>> GetAvailableVehiclesAsync(int requiredCapacity, CancellationToken cancellationToken = default)
        => await _dbSet
            .Where(v => v.Status == VehicleStatus.Available && v.Capacity >= requiredCapacity)
            .ToListAsync(cancellationToken);
}
