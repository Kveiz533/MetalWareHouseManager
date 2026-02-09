using MSM.Application.Abstractions.Queries;
using MSM.Domain.Rolls;

namespace MSM.Application.Abstractions.Repositories;

public interface IRollsRepository
{
    public void Add(Roll roll);

    public Task<Roll?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    
    public Task<IEnumerable<Roll>> GetByFilterAsync(RollsFilterQuery rollsFilterQuery, CancellationToken cancellationToken);

    public void Update(Roll roll);

    public Task<IEnumerable<Roll>> GetAllForPeriodAsync(RollsPeriodsQuery rollsPeriodsQuery, CancellationToken cancellationToken);
}
