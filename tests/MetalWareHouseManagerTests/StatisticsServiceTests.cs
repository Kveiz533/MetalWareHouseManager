using FluentAssertions;
using MSM.Application.Abstractions;
using MSM.Application.Abstractions.Queries;
using MSM.Application.Contracts.Statistics.Operations;
using MSM.Application.Services;
using MSM.Domain.Rolls;
using MSM.Domain.ValueObjects;
using NSubstitute;
using Xunit;

namespace MetalWareHouseManagerTests;

public class StatisticsServiceTests
{
    private readonly IPersistenceContext _context;
    private readonly StatisticsService _sut;

    public StatisticsServiceTests()
    {
        _context = Substitute.For<IPersistenceContext>();
        _sut = new StatisticsService(_context);
    }

    [Fact]
    public async Task GetStats_EmptyWarehouse_ShouldReturnZeroMetrics()
    {
        // Arrange
        _context.RollsRepository.GetAllForPeriodAsync(Arg.Any<RollsPeriodsQuery>(), default)
            .Returns(new List<Roll>());

        // Act
        var response = await _sut.GetStatisticsAsync(new GetStatistics.Request(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow), default);

        // Assert
        var success = response.Should().BeOfType<GetStatistics.Response.Success>().Subject;
        var dto = success.GetStatisticsDto;

        dto.AverageWeight.Should().Be(0);
        dto.AddedCount.Should().Be(0);
    }

    [Fact]
    public async Task GetStats_ShouldCalculateAverageCorrectly()
    {
        // Arrange
        var start = DateTimeOffset.UtcNow.AddDays(-1);
        var end = DateTimeOffset.UtcNow;
        var rolls = new List<Roll> {
            new(Guid.NewGuid(), new Length(10), new Weight(100), start, null),
            new(Guid.NewGuid(), new Length(20), new Weight(300), start, null)
        };
        _context.RollsRepository.GetAllForPeriodAsync(Arg.Any<RollsPeriodsQuery>(), default).Returns(rolls);

        // Act
        var response = await _sut.GetStatisticsAsync(new GetStatistics.Request(start, end), default);

        // Assert
        var dto = response.Should().BeOfType<GetStatistics.Response.Success>().Subject.GetStatisticsDto;

        dto.AverageWeight.Should().Be(200); 
        dto.TotalWeight.Should().Be(400);
    }

    [Fact]
    public async Task GetStats_StayDuration_ShouldCalculateMinMaxDurations()
    {
        // Arrange
        var added = DateTimeOffset.UtcNow.AddDays(-10);
        var removedShort = added.AddDays(2);
        var removedLong = added.AddDays(8);
    
        var rolls = new List<Roll> {
            new(Guid.NewGuid(), new Length(10), new Weight(100), added, removedShort),
            new(Guid.NewGuid(), new Length(10), new Weight(100), added, removedLong)
        };

        _context.RollsRepository
            .GetAllForPeriodAsync(Arg.Any<RollsPeriodsQuery>(), Arg.Any<CancellationToken>())
            .Returns(rolls);

        // Act
        var response = await _sut.GetStatisticsAsync(new GetStatistics.Request(added, DateTimeOffset.UtcNow), default);

        // Assert
        var dto = response.Should().BeOfType<GetStatistics.Response.Success>().Subject.GetStatisticsDto;

        dto.MinStayDuration.Should().Be(TimeSpan.FromDays(2));
        dto.MaxStayDuration.Should().Be(TimeSpan.FromDays(8));
    }

    [Fact]
    public async Task GetStats_DailyStats_ShouldIdentifyPeakDays()
    {
        // Arrange
        var day1 = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var day2 = day1.AddDays(1);
        
        var rolls = new List<Roll> {
            new(Guid.NewGuid(), new Length(10), new Weight(100), day1, day1.AddHours(1)),
            new(Guid.NewGuid(), new Length(10), new Weight(500), day2, null)
        };
        _context.RollsRepository.GetAllForPeriodAsync(Arg.Any<RollsPeriodsQuery>(), default).Returns(rolls);

        // Act
        var response = await _sut.GetStatisticsAsync(new GetStatistics.Request(day1, day2), default);

        // Assert
        var dto = response.Should().BeOfType<GetStatistics.Response.Success>().Subject.GetStatisticsDto;

        dto.DayWithMaxWeight.Should().NotBeNull();
        dto.DayWithMaxWeight!.Value.Should().Be(500);
        dto.DayWithMaxWeight.Date.Date.Should().Be(day2.Date);
    }

    [Fact]
    public async Task GetStats_AddedRemovedCounts_ShouldFilterByExactPeriod()
    {
        // Arrange
        var from = new DateTimeOffset(2025, 1, 5, 0, 0, 0, TimeSpan.Zero);
        var to = from.AddDays(2);

        var rolls = new List<Roll> {
            new(Guid.NewGuid(), new Length(1), new Weight(1), from.AddDays(-1), null), 
            new(Guid.NewGuid(), new Length(1), new Weight(1), from.AddDays(1), null),  
        };
        _context.RollsRepository.GetAllForPeriodAsync(new RollsPeriodsQuery(from, to), default).Returns(rolls);

        // Act
        var response = await _sut.GetStatisticsAsync(new GetStatistics.Request(from, to), default);

        // Assert
        var dto = response.Should().BeOfType<GetStatistics.Response.Success>().Subject.GetStatisticsDto;

        dto.AddedCount.Should().Be(1);
    }
}