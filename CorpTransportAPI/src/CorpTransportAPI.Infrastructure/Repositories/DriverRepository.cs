using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Enums;
using CorpTransportAPI.Domain.Interfaces.Repositories;
using CorpTransportAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CorpTransportAPI.Infrastructure.Repositories;

public class DriverRepository : GenericRepository<Driver>, IDriverRepository
{
    public DriverRepository(AppDbContext context) : base(context) { }

    public async Task<Driver?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(d => d.Email == email, cancellationToken);

    public async Task<IReadOnlyList<Driver>> GetByStatusAsync(DriverStatus status, CancellationToken cancellationToken = default)
        => await _dbSet.Where(d => d.Status == status).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Driver>> GetAvailableDriversAsync(CancellationToken cancellationToken = default)
        => await _dbSet.Where(d => d.Status == DriverStatus.Available).ToListAsync(cancellationToken);
}
