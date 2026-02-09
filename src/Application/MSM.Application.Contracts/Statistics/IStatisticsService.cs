using MSM.Application.Contracts.Statistics.Operations;

namespace MSM.Application.Contracts.Statistics;

public interface IStatisticsService
{
    Task<GetStatistics.Response> GetStatisticsAsync(GetStatistics.Request request, CancellationToken cancellationToken);
}