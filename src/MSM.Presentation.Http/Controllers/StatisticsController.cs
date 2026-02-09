using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MSM.Application.Contracts.Statistics;
using MSM.Application.Contracts.Statistics.Operations;
using MSM.Presentation.Http.Models;


namespace MSM.Presentation.Http.Controllers;

[ApiController]
[Route("api/statistics")]
public sealed class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsController(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }


    [HttpGet]
    public async Task<ActionResult<GetStatistics.Response>> GetStatistics(
        [FromQuery] GetRollStatisticsRequest httpRequest,
        CancellationToken cancellationToken)
    {
        var request = new GetStatistics.Request(httpRequest.DateFrom, httpRequest.DateTo);

        var response = await _statisticsService.GetStatisticsAsync(request, cancellationToken);

        return response switch
        {
            GetStatistics.Response.Success success => Ok(success.GetStatisticsDto),
            GetStatistics.Response.Failure failure => BadRequest(failure.Error),
            _ => throw new UnreachableException(),
        };
    }
}