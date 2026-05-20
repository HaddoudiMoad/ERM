using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reviews")]
public sealed class ReviewsController(IReviewService reviewService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ReviewResponse>> GetAll(CancellationToken cancellationToken) =>
        reviewService.GetAllAsync(cancellationToken);

    [HttpPost]
    public Task<ReviewResponse> Create(CreateReviewRequest request, CancellationToken cancellationToken) =>
        reviewService.CreateAsync(request, cancellationToken);

    [HttpPost("{id:guid}/decision")]
    public Task<ReviewResponse> Decide(Guid id, CreateReviewDecisionRequest request, CancellationToken cancellationToken) =>
        reviewService.DecideAsync(id, request, cancellationToken);
}
