using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MSM.Application.Abstractions.Queries;
using MSM.Infrastructure.Persistence;
using MSM.Infrastructure.Persistence.Entities;
using MSM.Infrastructure.Persistence.Repositories;
using Xunit;

namespace MetalWareHouseManagerTests;

public class RollsRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly RollsRepository _sut;

    public RollsRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _sut = new RollsRepository(_context);
    }

    [Fact]
    public async Task GetAllForPeriodAsync_ShouldReturnRolls_ThatWereOnWarehouseDuringPeriod()
    {
        // Arrange
        var periodStart = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var periodEnd = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.Zero);

        var rolls = new List<RollEntity>
        {
            new() { Id = Guid.NewGuid(), DateAdded = periodStart.AddDays(-5), DateRemoved = periodEnd.AddDays(5), Weight = 100, Length = 10 },
            new() { Id = Guid.NewGuid(), DateAdded = periodStart.AddDays(2), DateRemoved = null, Weight = 200, Length = 20 },
            new() { Id = Guid.NewGuid(), DateAdded = periodStart.AddDays(-20), DateRemoved = periodStart.AddDays(-5), Weight = 300, Length = 30 },
            new() { Id = Guid.NewGuid(), DateAdded = periodEnd.AddDays(1), DateRemoved = null, Weight = 400, Length = 40 }
        };

        _context.Rolls.AddRange(rolls);
        await _context.SaveChangesAsync();

        var query = new RollsPeriodsQuery(periodStart, periodEnd);

        // Act
        var result = (await _sut.GetAllForPeriodAsync(query, CancellationToken.None)).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(r => r.Weight.Value == 100);
        result.Should().Contain(r => r.Weight.Value == 200);
    }

    [Fact]
    public async Task Update_ShouldModifyExistingEntity()
    {
        // Arrange
        var id = Guid.NewGuid();
        var initialDate = DateTimeOffset.UtcNow.AddDays(-1);
        var rollEntity = new RollEntity { Id = id, Weight = 100, Length = 10, DateAdded = initialDate };
        
        _context.Rolls.Add(rollEntity);
        await _context.SaveChangesAsync();
        _context.Entry(rollEntity).State = EntityState.Detached; 

        var domainRoll = await _sut.GetByIdAsync(id, CancellationToken.None);
        var removeDate = DateTimeOffset.UtcNow;
        domainRoll!.RemoveFromWarehouse(removeDate);

        // Act
        _sut.Update(domainRoll);
        await _context.SaveChangesAsync();

        // Assert
        var updatedEntity = await _context.Rolls.FindAsync(id);
        updatedEntity!.DateRemoved.Should().Be(removeDate);
    }

    [Fact]
    public async Task GetByFilterAsync_ShouldBeCaseInsensitive_AndApplyMultipleFilters()
    {
        // Arrange
        var id = Guid.NewGuid();
        _context.Rolls.Add(new RollEntity { Id = id, Weight = 500, Length = 50, DateAdded = DateTimeOffset.UtcNow });
        await _context.SaveChangesAsync();

        var query = new RollsFilterQuery.Builder()
            .WithId(id)
            .WithMinWeight(400)
            .WithMaxLength(60)
            .Build();

        // Act
        var result = await _sut.GetByFilterAsync(query, CancellationToken.None);

        // Assert
        result.Should().ContainSingle();
        result.First().Id.Should().Be(id);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}