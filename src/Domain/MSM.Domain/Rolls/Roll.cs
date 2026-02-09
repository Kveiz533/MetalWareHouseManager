using MSM.Domain.Rolls.ResultTypes;
using MSM.Domain.ValueObjects;

namespace MSM.Domain.Rolls;

public sealed class Roll
{
    public Guid Id { get; }
    
    public Length Length { get; }
    
    public Weight Weight { get; }
    
    public DateTimeOffset DateAdded { get; }
    
    public DateTimeOffset? DateRemoved {  get; private set; }
    
    public bool IsOnWarehouse => DateRemoved == null;

    public Roll(Guid id, Length length, Weight weight, DateTimeOffset dateAdded, DateTimeOffset? dateRemoved)
    {
        Id = id;
        Length = length;
        Weight = weight;
        DateAdded = dateAdded;
        DateRemoved = dateRemoved;
    }
    
    public RemoveResult RemoveFromWarehouse(DateTimeOffset removalDate)
    {
        if (DateRemoved.HasValue)
        {
            return new RemoveResult.Failure("Already removed");
        }

        if (removalDate < DateAdded)
        {
            return new RemoveResult.Failure("Removal date cannot be before added date");
        }

        if (removalDate > DateTimeOffset.UtcNow)
        {
            return new RemoveResult.Failure("Removal date cannot be in the future");
        }
        
        DateRemoved = removalDate;
        return new RemoveResult.Success();
    }
    
}