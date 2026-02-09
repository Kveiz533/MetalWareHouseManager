using MSM.Application.Contracts.Rolls.Models;

namespace MSM.Application.Contracts.Rolls.Operations;


public static class GetFilteredRolls
{
    public readonly record struct Request(
        Guid? Id,

        double? MinWeight,
        double? MaxWeight,
    
        double? MinLength,
        double? MaxLength,

        DateTimeOffset? DateAddedFrom,
        DateTimeOffset? DateAddedTo,
    
        DateTimeOffset? DateRemovedFrom,
        DateTimeOffset? DateRemovedTo
        );

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(GetFilteredRollsDto GetFilteredRollsDto) : Response;

        public sealed record Failure(string Error) : Response;
    }
}