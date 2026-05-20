using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/links")]
public sealed class LinksController(ITraceabilityService traceabilityService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<RequirementLinkResponse>> GetAll([FromQuery] Guid? requirementId, CancellationToken cancellationToken) =>
        traceabilityService.GetLinksAsync(requirementId, cancellationToken);

    [HttpPost]
    public Task<RequirementLinkResponse> Create(CreateRequirementLinkRequest request, CancellationToken cancellationToken) =>
        traceabilityService.CreateLinkAsync(request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await traceabilityService.DeleteLinkAsync(id, cancellationToken);
        return NoContent();
    }
}
