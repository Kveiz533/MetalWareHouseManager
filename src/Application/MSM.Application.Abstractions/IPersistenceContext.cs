using MSM.Application.Abstractions.Repositories;

namespace MSM.Application.Abstractions;


public interface IPersistenceContext
{
    IRollsRepository RollsRepository { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken); 
}