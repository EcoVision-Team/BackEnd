using EcoVision.DAL.Context;
namespace EcoVision.DAL.UnitOfWorks;

// Wraps SaveChanges so the BLL never has to know about EF Core.
// Everything changed through the repositories is committed in a single call.
public class UnitOfWork : IUnitOfWork
{
    private readonly EcoVisionDbContext _context;

    public UnitOfWork(EcoVisionDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
}

