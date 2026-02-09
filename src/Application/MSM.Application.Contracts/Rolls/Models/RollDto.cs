namespace MSM.Application.Contracts.Rolls.Models;

public sealed record RollDto(
    Guid Id,
    double Weight,
    double Length,
    DateTimeOffset DateAdded,
    DateTimeOffset? DateRemoved
    );