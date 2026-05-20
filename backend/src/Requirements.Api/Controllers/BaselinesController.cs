using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/baselines")]
public sealed class BaselinesController(IBaselineService baselineService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<BaselineResponse>> GetAll([FromQuery] Guid? projectId, CancellationToken cancellationToken) =>
        baselineService.GetAllAsync(projectId, cancellationToken);

    [HttpPost]
    public Task<BaselineResponse> Create(CreateBaselineRequest request, CancellationToken cancellationToken) =>
        baselineService.CreateAsync(request, cancellationToken);

    [HttpGet("{id:guid}/compare")]
    public Task<BaselineComparisonResponse> Compare(Guid id, CancellationToken cancellationToken) =>
        baselineService.CompareAsync(id, cancellationToken);
}
