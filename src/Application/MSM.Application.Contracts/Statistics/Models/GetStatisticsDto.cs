namespace MSM.Application.Contracts.Statistics.Models;

public sealed record GetStatisticsDto(
    int AddedCount,
    int RemovedCount,
    double AverageLength,
    double AverageWeight,
    double MaxLength,
    double MinLength,
    double MaxWeight,
    double MinWeight,
    double TotalWeight,
    TimeSpan? MaxStayDuration,
    TimeSpan? MinStayDuration,

    DateStat? DayWithMinCount,
    DateStat? DayWithMaxCount,
    DateStat? DayWithMinWeight,
    DateStat? DayWithMaxWeight
    );