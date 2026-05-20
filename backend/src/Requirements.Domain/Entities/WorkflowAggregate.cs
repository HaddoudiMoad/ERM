using Requirements.Domain.Enums;

namespace Requirements.Domain.Entities;

public sealed class Review
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RequirementId { get; set; }
    public Requirement? Requirement { get; set; }
    public Guid RequestedBy { get; set; }
    public User? RequestedByUser { get; set; }
    public Guid ReviewerId { get; set; }
    public User? Reviewer { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Requested;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public List<ReviewDecision> Decisions { get; set; } = [];
}

public sealed class ReviewDecision
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReviewId { get; set; }
    public Review? Review { get; set; }
    public Guid ReviewerId { get; set; }
    public User? Reviewer { get; set; }
    public ReviewDecisionType Decision { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class Baseline
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CreatedBy { get; set; }
    public User? CreatedByUser { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<BaselineItem> Items { get; set; } = [];
}

public sealed class BaselineItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BaselineId { get; set; }
    public Baseline? Baseline { get; set; }
    public Guid RequirementId { get; set; }
    public Requirement? Requirement { get; set; }
    public Guid RequirementVersionId { get; set; }
    public RequirementVersion? RequirementVersion { get; set; }
}
