using MSM.Domain.Rolls;
using MSM.Domain.ValueObjects;
using MSM.Infrastructure.Persistence.Entities;

namespace MSM.Infrastructure.Persistence.Mapping;


public static class RollEntityMappingExtension
{
    public static Roll ToDomain(this RollEntity rollEntity)
    {
        return new Roll(
            id: rollEntity.Id,
            length: new Length(rollEntity.Length),
            weight: new Weight(rollEntity.Weight),
            dateAdded: rollEntity.DateAdded,
            dateRemoved: rollEntity.DateRemoved
            );
    }  
    
    public static RollEntity ToEntity(this Roll roll)
    {
        return new RollEntity
        {
            Id = roll.Id,
            Length = roll.Length.Value,
            Weight = roll.Weight.Value,
            DateAdded = roll.DateAdded,
            DateRemoved = roll.DateRemoved
        };
    }
}