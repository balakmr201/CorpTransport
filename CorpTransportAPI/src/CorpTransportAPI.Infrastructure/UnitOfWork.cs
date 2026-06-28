using CorpTransportAPI.Domain.Interfaces;
using CorpTransportAPI.Domain.Interfaces.Repositories;
using CorpTransportAPI.Infrastructure.Data;
using CorpTransportAPI.Infrastructure.Repositories;

namespace CorpTransportAPI.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IVehicleRepository Vehicles { get; }
    public IDriverRepository Drivers { get; }
    public ITripRepository Trips { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Vehicles = new VehicleRepository(context);
        Drivers = new DriverRepository(context);
        Trips = new TripRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
