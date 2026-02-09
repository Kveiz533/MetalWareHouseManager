using MSM.Application.Contracts.Statistics.Models;

namespace MSM.Application.Contracts.Statistics.Operations;


public static class GetStatistics
{
    public readonly record struct Request(
        DateTimeOffset DateFrom,
        DateTimeOffset DateTo
    );

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(GetStatisticsDto GetStatisticsDto) : Response;

        public sealed record Failure(string Error) : Response;
    }
}