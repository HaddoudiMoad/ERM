using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/requirements")]
public sealed class RequirementsController(IRequirementService requirementService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<RequirementResponse>> GetAll([FromQuery] Guid? moduleId, [FromQuery] string? search, CancellationToken cancellationToken) =>
        requirementService.GetAllAsync(moduleId, search, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<RequirementResponse> GetById(Guid id, CancellationToken cancellationToken) =>
        requirementService.GetByIdAsync(id, cancellationToken);

    [HttpGet("tree/{moduleId:guid}")]
    public Task<IReadOnlyList<RequirementTreeNode>> GetTree(Guid moduleId, CancellationToken cancellationToken) =>
        requirementService.GetTreeAsync(moduleId, cancellationToken);

    [HttpGet("{id:guid}/history")]
    public Task<IReadOnlyList<RequirementHistoryItem>> GetHistory(Guid id, CancellationToken cancellationToken) =>
        requirementService.GetHistoryAsync(id, cancellationToken);

    [HttpPost]
    public Task<RequirementResponse> Create(CreateRequirementRequest request, CancellationToken cancellationToken) =>
        requirementService.CreateAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<RequirementResponse> Update(Guid id, UpdateRequirementRequest request, CancellationToken cancellationToken) =>
        requirementService.UpdateAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/approve")]
    public Task<RequirementResponse> Approve(Guid id, [FromBody] ApproveRequirementRequest request, CancellationToken cancellationToken) =>
        requirementService.ApproveAsync(id, request.Comment, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await requirementService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

public sealed record ApproveRequirementRequest(string? Comment);
