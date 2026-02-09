using MSM.Application.Contracts.Rolls.Models;
using MSM.Domain.Rolls;

namespace MSM.Application.Mapping;

public static class RollMappingExtension
{
    public static RollDto MapToDto(this Roll roll)
    {
        return new RollDto(
            Id: roll.Id,
            Length: roll.Length.Value,
            Weight: roll.Weight.Value,
            DateAdded: roll.DateAdded,
            DateRemoved: roll.DateRemoved
        );
    }
}