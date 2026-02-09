using MSM.Application.Contracts.Rolls.Operations;

namespace MSM.Application.Contracts.Rolls;

public interface IRollsService
{
    Task<AddRoll.Response> AddRollAsync(AddRoll.Request request, CancellationToken cancellationToken);

    Task<DeleteRoll.Response> DeleteRollAsync(DeleteRoll.Request request, CancellationToken cancellationToken);

    Task<GetFilteredRolls.Response> GetFilteredRollsAsync(GetFilteredRolls.Request request, CancellationToken cancellationToken);
}