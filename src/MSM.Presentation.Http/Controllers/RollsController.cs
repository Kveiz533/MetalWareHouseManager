using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MSM.Application.Contracts.Rolls;
using MSM.Application.Contracts.Rolls.Models;
using MSM.Application.Contracts.Rolls.Operations;
using MSM.Presentation.Http.Mapping;
using MSM.Presentation.Http.Models;

namespace MSM.Presentation.Http.Controllers;


[ApiController]
[Route("/api/rolls")]
public sealed class RollsController : ControllerBase
{
    private readonly IRollsService  _rollsService;

    public RollsController(IRollsService rollsService)
    {
        _rollsService = rollsService;
    }

    [HttpPost]
    public async Task<ActionResult<RollDto>> AddRoll([FromBody] AddRollRequest httpRequest, CancellationToken cancellationToken)
    {
        var request = new AddRoll.Request(
            Length: httpRequest.Length.Value,
            Weight: httpRequest.Weight.Value
            );
        
        AddRoll.Response response = await _rollsService.AddRollAsync(request, cancellationToken);
        
        return response switch
        {
            AddRoll.Response.Success success => CreatedAtAction(nameof(AddRoll), success.RollDto),
            AddRoll.Response.Failure failure => BadRequest(failure.Error),
            _ => throw new UnreachableException(),
        };
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<RollDto>> DeleteRoll([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var request = new DeleteRoll.Request(
            Id: id
        );
        
        DeleteRoll.Response response = await _rollsService.DeleteRollAsync(request, cancellationToken);
        
        return response switch
        {
            DeleteRoll.Response.Success success => Ok(success.RollDto),
            DeleteRoll.Response.Failure failure => NotFound(failure.Error),
            _ => throw new UnreachableException(),
        };
    }

    [HttpGet("filter")]
    public async Task<ActionResult<GetFilteredRollsDto>> GetFilteredRolls([FromQuery] GetFilteredRollsRequest httpRequest,
        CancellationToken cancellationToken)
    {
        
        var request = httpRequest.MapToApplicationRequest();
        
        GetFilteredRolls.Response response = await _rollsService.GetFilteredRollsAsync(request, cancellationToken);
        
        return response switch
        {
            GetFilteredRolls.Response.Success success => Ok(success.GetFilteredRollsDto),
            GetFilteredRolls.Response.Failure failure => BadRequest(failure.Error),
            _ => throw new UnreachableException(),
        };
    }
}