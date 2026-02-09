using System.ComponentModel.Design.Serialization;
using MSM.Application.Contracts.Rolls.Models;
using MSM.Domain.Rolls;

namespace MSM.Application.Mapping;


public static class FilterMappingExtension
{
    public static GetFilteredRollsDto MapToDto(this IEnumerable<Roll> rolls)
    {
        return new GetFilteredRollsDto(rolls.Select(roll => roll.MapToDto()));
    }
}