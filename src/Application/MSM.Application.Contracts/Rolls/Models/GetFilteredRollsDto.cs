namespace MSM.Application.Contracts.Rolls.Models;

public sealed record GetFilteredRollsDto(IEnumerable<RollDto> Rolls);
