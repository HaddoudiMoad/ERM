using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/modules")]
public sealed class ModulesController(IModuleService moduleService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ModuleResponse>> GetAll([FromQuery] Guid? projectId, CancellationToken cancellationToken) =>
        moduleService.GetAllAsync(projectId, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<ModuleResponse> GetById(Guid id, CancellationToken cancellationToken) =>
        moduleService.GetByIdAsync(id, cancellationToken);

    [HttpPost]
    public Task<ModuleResponse> Create(CreateModuleRequest request, CancellationToken cancellationToken) =>
        moduleService.CreateAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<ModuleResponse> Update(Guid id, UpdateModuleRequest request, CancellationToken cancellationToken) =>
        moduleService.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await moduleService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
