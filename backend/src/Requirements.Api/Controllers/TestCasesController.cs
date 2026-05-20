using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/test-cases")]
public sealed class TestCasesController(ITestCaseService testCaseService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<TestCaseResponse>> GetAll([FromQuery] Guid? projectId, CancellationToken cancellationToken) =>
        testCaseService.GetAllAsync(projectId, cancellationToken);

    [HttpPost]
    public Task<TestCaseResponse> Create(CreateTestCaseRequest request, CancellationToken cancellationToken) =>
        testCaseService.CreateAsync(request, cancellationToken);

    [HttpPost("{id:guid}/requirements")]
    public Task<TestCaseResponse> LinkRequirement(Guid id, LinkTestCaseRequest request, CancellationToken cancellationToken) =>
        testCaseService.LinkRequirementAsync(id, request, cancellationToken);
}
