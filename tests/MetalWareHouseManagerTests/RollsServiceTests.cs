using FluentAssertions;
using MSM.Application.Abstractions;
using MSM.Application.Abstractions.Queries;
using MSM.Application.Contracts.Rolls.Operations;
using MSM.Application.Services;
using MSM.Domain.Rolls;
using MSM.Domain.ValueObjects;
using NSubstitute;
using Xunit;

namespace MetalWareHouseManagerTests;

public class RollsServiceTests
{
    private readonly IPersistenceContext _context;
    private readonly RollsService _sut;

    public RollsServiceTests()
    {
        _context = Substitute.For<IPersistenceContext>();
        _sut = new RollsService(_context);
    }

    [Fact]
    public async Task AddRoll_ValidRequest_ShouldReturnSuccessWithDto()
    {
        // Arrange
        var request = new AddRoll.Request(10, 100);
    
        // Act
        var response = await _sut.AddRollAsync(request, default);

        // Assert
        response.Should().BeOfType<AddRoll.Response.Success>();
        _context.RollsRepository.Received(1).Add(Arg.Any<Roll>());
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteRoll_ExistingId_ShouldUpdateAndReturnSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var roll = new Roll(id, new Length(10), new Weight(100), DateTimeOffset.UtcNow, null);
        _context.RollsRepository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(roll);

        // Act
        var response = await _sut.DeleteRollAsync(new DeleteRoll.Request(id), default);

        // Assert
        response.Should().BeOfType<DeleteRoll.Response.Success>();
        roll.DateRemoved.Should().NotBeNull();
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteRoll_NonExistingId_ShouldReturnFailure()
    {
        // Arrange
        var id = Guid.NewGuid();
        _context.RollsRepository.GetByIdAsync(Arg.Any<Guid>(), default).Returns((Roll)null!);

        // Act
        var response = await _sut.DeleteRollAsync(new DeleteRoll.Request(id), default);

        // Assert
        response.Should().BeOfType<DeleteRoll.Response.Failure>();
    }

    [Fact]
    public async Task GetFilteredRolls_ShouldCallRepositoryWithCorrectQuery()
    {
        // Arrange
        var request = new GetFilteredRolls.Request 
        { 
            Id = Guid.NewGuid(), 
            MinWeight = 50.0 
        };
        _context.RollsRepository.GetByFilterAsync(Arg.Any<RollsFilterQuery>(), default).Returns(new List<Roll>());

        // Act
        await _sut.GetFilteredRollsAsync(request, default);

        // Assert
        await _context.RollsRepository.Received(1).GetByFilterAsync(
            Arg.Is<RollsFilterQuery>(q => q.Id == request.Id && q.MinWeight == 50), 
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddRoll_ShouldGenerateUniqueIdForEachCall()
    {
        // Arrange
        var request = new AddRoll.Request(10, 100);
    
        // Act
        var res1 = (AddRoll.Response.Success)await _sut.AddRollAsync(request, default);
        var res2 = (AddRoll.Response.Success)await _sut.AddRollAsync(request, default);

        // Assert
        res1.RollDto.Id.Should().NotBe(res2.RollDto.Id);
    }
}