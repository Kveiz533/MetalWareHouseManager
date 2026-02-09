using Microsoft.EntityFrameworkCore;
using MSM.Application.Abstractions.Queries;
using MSM.Application.Abstractions.Repositories;
using MSM.Domain.Rolls;
using MSM.Infrastructure.Persistence.FilterExtensions;
using MSM.Infrastructure.Persistence.Mapping;

namespace MSM.Infrastructure.Persistence.Repositories;

public sealed class RollsRepository : IRollsRepository
{
    private readonly AppDbContext _context;

    public RollsRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public void Add(Roll roll)
    {
        _context.Rolls.Add(roll.ToEntity());
    }
    
    public async Task<IEnumerable<Roll>> GetByFilterAsync(RollsFilterQuery rollsFilterQuery, CancellationToken cancellationToken)
    {
        var entities = await _context.Rolls
            .AsNoTracking()
            .FilterById(rollsFilterQuery.Id)
            // .FilterByWeight(rollsFilterQuery.MinWeight, rollsFilterQuery.MaxWeight)
            // .FilterByLength(rollsFilterQuery.MinLength, rollsFilterQuery.MaxLength)
            // .FilterByDateAdded(rollsFilterQuery.DateAddedFrom, rollsFilterQuery.DateAddedTo)
            // .FilterByDateRemoved(rollsFilterQuery.DateRemovedFrom, rollsFilterQuery.DateRemovedTo)
            .ToListAsync(cancellationToken);
    
        Console.WriteLine(222);
        Console.WriteLine(entities[0]);
        
        return entities.Select(e => e.ToDomain());
    }
    
    public async Task<Roll?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await _context.Rolls
            .AsNoTracking() 
            .FirstOrDefaultAsync(rollEntity => rollEntity.Id == id, cancellationToken);
            
        return entity?.ToDomain();
    }

    public void Update(Roll roll)
    {
        var entity = roll.ToEntity();
        _context.Rolls.Update(entity);
    }

    public async Task<IEnumerable<Roll>> GetAllForPeriodAsync(RollsPeriodsQuery rollsPeriodsQuery, CancellationToken cancellationToken)
    {
        var entities = await _context.Rolls
            .AsNoTracking()
            .Where(e => 
                e.DateAdded <= rollsPeriodsQuery.DateTo && 
                (e.DateRemoved == null || e.DateRemoved >= rollsPeriodsQuery.DateFrom)
            )
            .ToListAsync(cancellationToken);

        return entities.Select(e => e.ToDomain());
    }
}