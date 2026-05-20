using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects")]
public sealed class ProjectsController(IProjectService projectService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ProjectResponse>> GetAll(CancellationToken cancellationToken) =>
        projectService.GetAllAsync(cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<ProjectResponse> GetById(Guid id, CancellationToken cancellationToken) =>
        projectService.GetByIdAsync(id, cancellationToken);

    [HttpPost]
    public Task<ProjectResponse> Create(CreateProjectRequest request, CancellationToken cancellationToken) =>
        projectService.CreateAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<ProjectResponse> Update(Guid id, UpdateProjectRequest request, CancellationToken cancellationToken) =>
        projectService.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await projectService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
