using MSM.Application.Abstractions;
using MSM.Application.Abstractions.Repositories;
using MSM.Domain.Rolls;

namespace MSM.Infrastructure.Persistence;

public sealed class PersistenceContext : IPersistenceContext
{
    private readonly AppDbContext _db;
    
    public PersistenceContext(
        AppDbContext db, 
        IRollsRepository rollsRepository)
    {
        _db = db;
        RollsRepository = rollsRepository;
    }
            
    public IRollsRepository RollsRepository { get; }
    
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) 
        => _db.SaveChangesAsync(cancellationToken);
}