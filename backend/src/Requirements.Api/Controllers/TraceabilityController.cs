using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;
using Requirements.Domain.Enums;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/traceability")]
public sealed class TraceabilityController(ITraceabilityService traceabilityService) : ControllerBase
{
    [HttpGet("matrix")]
    public Task<IReadOnlyList<TraceabilityMatrixRow>> Matrix(
        [FromQuery] Guid? projectId,
        [FromQuery] RequirementLinkType? linkType,
        [FromQuery] RequirementLinkStatus? status,
        CancellationToken cancellationToken) =>
        traceabilityService.GetMatrixAsync(projectId, linkType, status, cancellationToken);

    [HttpGet("impact/{requirementId:guid}")]
    public Task<ImpactAnalysisResponse> Impact(Guid requirementId, CancellationToken cancellationToken) =>
        traceabilityService.GetImpactAsync(requirementId, cancellationToken);
}
