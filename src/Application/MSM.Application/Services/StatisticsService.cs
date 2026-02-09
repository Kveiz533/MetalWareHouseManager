using MSM.Application.Abstractions;
using MSM.Application.Abstractions.Queries;
using MSM.Application.Contracts.Statistics;
using MSM.Application.Contracts.Statistics.Models;
using MSM.Application.Contracts.Statistics.Operations;
using MSM.Domain.Rolls;

namespace MSM.Application.Services;

public sealed class StatisticsService : IStatisticsService
{
    private readonly IPersistenceContext _context;

    public StatisticsService(IPersistenceContext context)
    {
        _context = context;
    }
    
    public async Task<GetStatistics.Response> GetStatisticsAsync(GetStatistics.Request request, CancellationToken cancellationToken)
    {
        if (request.DateFrom > request.DateTo)
        {
            return new GetStatistics.Response.Failure("DateFrom must be before DateTo");
        }
        
        var rollPeriodsQuery = new RollsPeriodsQuery.Builder()
            .WithDateFrom(request.DateFrom)
            .WithDateTo(request.DateTo)
            .Build();
        
        var rolls = await _context.RollsRepository.GetAllForPeriodAsync(rollPeriodsQuery, cancellationToken);
        var addedInPeriod = rolls.Where(r => r.DateAdded >= request.DateFrom && r.DateAdded <= request.DateTo).ToList();
        var removedInPeriod = rolls.Where(r => r.DateRemoved >= request.DateFrom && r.DateRemoved <= request.DateTo).ToList();
        
        var rollsOnWarehouse = rolls.Where(r => 
            r.DateAdded <= request.DateTo && (r.DateRemoved == null || r.DateRemoved >= request.DateFrom)
        ).ToList();
        
        double avgLength = rollsOnWarehouse.Any() ? rollsOnWarehouse.Average(r => r.Length.Value) : 0;
        double avgWeight = rollsOnWarehouse.Any() ? rollsOnWarehouse.Average(r => r.Weight.Value) : 0;
        double maxLen = rollsOnWarehouse.Any() ? rollsOnWarehouse.Max(r => r.Length.Value) : 0;
        double minLen = rollsOnWarehouse.Any() ? rollsOnWarehouse.Min(r => r.Length.Value) : 0;
        double maxWeight = rollsOnWarehouse.Any() ? rollsOnWarehouse.Max(r => r.Weight.Value) : 0;
        double minWeight = rollsOnWarehouse.Any() ? rollsOnWarehouse.Min(r => r.Weight.Value) : 0;
        double totalWeight = rollsOnWarehouse.Sum(r => r.Weight.Value);

        var durations = rolls
            .Where(r => r.DateRemoved.HasValue)
            .Select(r => r.DateRemoved.Value - r.DateAdded)
            .ToList();
        
        var dailyStats = CalculateDailyStats(rollsOnWarehouse, request.DateFrom, request.DateTo);

        return new GetStatistics.Response.Success(new GetStatisticsDto(
            AddedCount: addedInPeriod.Count,
            RemovedCount: removedInPeriod.Count,
            AverageLength: Math.Round(avgLength, 2),
            AverageWeight: Math.Round(avgWeight, 2),
            MaxLength: maxLen,
            MinLength: minLen,
            MaxWeight: maxWeight,
            MinWeight: minWeight,
            TotalWeight: totalWeight,
            MaxStayDuration: durations.Any() ? durations.Max() : null,
            MinStayDuration: durations.Any() ? durations.Min() : null,
            DayWithMinCount: dailyStats.minCount,
            DayWithMaxCount: dailyStats.maxCount,
            DayWithMinWeight: dailyStats.minWeight,
            DayWithMaxWeight: dailyStats.maxWeight
        ));
    }

    private (DateStat? minCount, DateStat? maxCount, 
             DateStat? minWeight, DateStat? maxWeight) 
             CalculateDailyStats(List<Roll> rolls, DateTimeOffset from, DateTimeOffset to)
    {
        var dailyResults = new List<(DateTime Date, int Count, double Weight)>();

        for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
        {
            var dayEnd = new DateTimeOffset(date).AddDays(1);
            var dayStart = new DateTimeOffset(date);

            var rollsThisDay = rolls.Where(r => r.DateAdded < dayEnd && (r.DateRemoved == null || r.DateRemoved >= dayStart)).ToList();
            
            dailyResults.Add((date, rollsThisDay.Count, rollsThisDay.Sum(r => r.Weight.Value)));
        }

        if (!dailyResults.Any())
        {
            return (null, null, null, null);
        }

        var minC = dailyResults.OrderBy(x => x.Count).First();
        var maxC = dailyResults.OrderByDescending(x => x.Count).First();
        var minW = dailyResults.OrderBy(x => x.Weight).First();
        var maxW = dailyResults.OrderByDescending(x => x.Weight).First();

        return (
            new DateStat(minC.Date, minC.Count),
            new DateStat(maxC.Date, maxC.Count),
            new DateStat(minW.Date, minW.Weight),
            new DateStat(maxW.Date, maxW.Weight)
        );
    }
}