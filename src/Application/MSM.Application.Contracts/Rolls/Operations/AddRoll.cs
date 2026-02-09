using MSM.Application.Contracts.Rolls.Models;

namespace MSM.Application.Contracts.Rolls.Operations;

public static class AddRoll
{
    public readonly record struct Request(double Length, double Weight);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(RollDto RollDto) : Response;

        public sealed record Failure(string Error) : Response;
    }
}