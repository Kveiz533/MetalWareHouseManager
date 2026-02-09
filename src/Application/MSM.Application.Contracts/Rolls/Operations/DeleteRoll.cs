using MSM.Application.Contracts.Rolls.Models;

namespace MSM.Application.Contracts.Rolls.Operations;

public static class DeleteRoll
{
    public readonly record struct Request(Guid Id);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(RollDto RollDto) : Response;

        public sealed record Failure(string Error) : Response;
    }
}