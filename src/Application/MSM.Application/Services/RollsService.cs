using MSM.Application.Abstractions;
using MSM.Application.Abstractions.Queries;
using MSM.Application.Contracts.Rolls;
using MSM.Application.Contracts.Rolls.Operations;
using MSM.Application.Mapping;
using MSM.Domain.Rolls;
using MSM.Domain.ValueObjects;

namespace MSM.Application.Services;

public sealed class RollsService : IRollsService
{
    private readonly IPersistenceContext _context;

    public RollsService(IPersistenceContext context)
    {
        _context = context;
    }
    
    public async Task<AddRoll.Response> AddRollAsync(AddRoll.Request request, CancellationToken cancellationToken)
    {
        var roll = new Roll(
            id: Guid.NewGuid(),
            length: new Length(request.Length),
            weight: new Weight(request.Weight),
            dateAdded: DateTimeOffset.UtcNow, 
            dateRemoved: null
            );
        
        _context.RollsRepository.Add(roll);

        await _context.SaveChangesAsync(cancellationToken);
        
        return new AddRoll.Response.Success(roll.MapToDto());
    }

    public async Task<DeleteRoll.Response> DeleteRollAsync(DeleteRoll.Request request, CancellationToken cancellationToken)
    {
        var roll = await _context.RollsRepository.GetByIdAsync(request.Id, cancellationToken);

        if (roll is null)
        {
            return new DeleteRoll.Response.Failure($"Roll with id: {request.Id} not found");
        }
        
        roll.RemoveFromWarehouse(DateTimeOffset.UtcNow);

        _context.RollsRepository.Update(roll);
        await _context.SaveChangesAsync(cancellationToken);

        return new DeleteRoll.Response.Success(roll.MapToDto());
    }

    public async Task<GetFilteredRolls.Response> GetFilteredRollsAsync(GetFilteredRolls.Request request, CancellationToken cancellationToken)
    {
        var resultsQuery = new RollsFilterQuery.Builder()
            .WithId(request.Id)
            .WithMaxLength(request.MaxLength)
            .WithMinLength(request.MinLength)
            .WithMaxWeight(request.MaxWeight)
            .WithMinWeight(request.MinWeight)
            .WithDateAddedFrom(request.DateAddedFrom)
            .WithDateRemovedFrom(request.DateRemovedFrom)
            .WithDateAddedTo(request.DateAddedTo)
            .WithDateRemovedTo(request.DateRemovedTo)
            .Build();
        
        var rolls = await _context.RollsRepository.GetByFilterAsync(resultsQuery, cancellationToken);
        
        return new GetFilteredRolls.Response.Success(rolls.MapToDto());
    }
}