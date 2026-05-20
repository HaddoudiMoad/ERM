using Requirements.Domain.Enums;

namespace Requirements.Application;

public sealed record UserResponse(Guid Id, string FullName, string Email, UserRole Role);

public sealed record LoginRequest(string Email, string Password);

public sealed record RegisterRequest(string FullName, string Email, string Password, UserRole Role);

public sealed record AuthResponse(string Token, UserResponse User);

public sealed record DashboardMetric(string Label, int Value);

public sealed record DashboardBucket(string Name, int Value);

public sealed record DashboardResponse(
    int TotalProjects,
    int TotalRequirements,
    int ApprovedRequirements,
    int RequirementsInReview,
    int OrphanRequirements,
    int UnverifiedRequirements,
    decimal TraceabilityCoverage,
    decimal VerificationCoverage,
    IReadOnlyList<DashboardBucket> RequirementsByStatus,
    IReadOnlyList<DashboardBucket> RequirementsByType,
    IReadOnlyList<DashboardBucket> RequirementsByPriority,
    IReadOnlyList<RequirementHistoryItem> RecentChanges);

public sealed record ProjectResponse(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string? Customer,
    ProjectStatus Status,
    Guid? OwnerId,
    string? OwnerName,
    int ModuleCount,
    int RequirementCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record CreateProjectRequest(
    string Code,
    string Name,
    string? Description,
    string? Customer,
    ProjectStatus Status,
    Guid? OwnerId);

public sealed record UpdateProjectRequest(
    string Code,
    string Name,
    string? Description,
    string? Customer,
    ProjectStatus Status,
    Guid? OwnerId);

public sealed record ModuleResponse(
    Guid Id,
    Guid ProjectId,
    string Name,
    string Prefix,
    string? Description,
    string NumberingFormat,
    ProjectStatus Status,
    Guid? OwnerId,
    string? OwnerName,
    int RequirementCount,
    DateTime CreatedAt);

public sealed record CreateModuleRequest(
    Guid ProjectId,
    string Name,
    string Prefix,
    string? Description,
    string? NumberingFormat,
    ProjectStatus Status,
    Guid? OwnerId);

public sealed record UpdateModuleRequest(
    string Name,
    string Prefix,
    string? Description,
    string? NumberingFormat,
    ProjectStatus Status,
    Guid? OwnerId);

public sealed record RequirementResponse(
    Guid Id,
    Guid ModuleId,
    Guid? ParentId,
    string RequirementCode,
    string Title,
    string Description,
    RequirementType Type,
    RequirementStatus Status,
    RequirementPriority Priority,
    string? Criticality,
    VerificationMethod? VerificationMethod,
    string? Rationale,
    string? Source,
    Guid? OwnerId,
    string? OwnerName,
    Guid? AuthorId,
    string? AuthorName,
    int Version,
    int OrderIndex,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int LinkCount,
    int TestCaseCount);

public sealed record RequirementTreeNode(
    Guid Id,
    Guid ModuleId,
    Guid? ParentId,
    string RequirementCode,
    string Title,
    RequirementType Type,
    RequirementStatus Status,
    RequirementPriority Priority,
    int OrderIndex,
    IReadOnlyList<RequirementTreeNode> Children);

public sealed record CreateRequirementRequest(
    Guid ModuleId,
    Guid? ParentId,
    string Title,
    string Description,
    RequirementType Type,
    RequirementPriority Priority,
    string? Criticality,
    VerificationMethod? VerificationMethod,
    string? Rationale,
    string? Source,
    Guid? OwnerId);

public sealed record UpdateRequirementRequest(
    Guid? ParentId,
    string Title,
    string Description,
    RequirementType Type,
    RequirementStatus Status,
    RequirementPriority Priority,
    string? Criticality,
    VerificationMethod? VerificationMethod,
    string? Rationale,
    string? Source,
    Guid? OwnerId,
    int OrderIndex,
    string? ChangeReason);

public sealed record RequirementHistoryItem(
    Guid Id,
    Guid RequirementId,
    string RequirementCode,
    int Version,
    string? ChangeReason,
    string? ChangedByName,
    DateTime ChangedAt);

public sealed record CreateRequirementLinkRequest(
    Guid SourceRequirementId,
    Guid TargetRequirementId,
    RequirementLinkType LinkType,
    RequirementLinkStatus Status);

public sealed record RequirementLinkResponse(
    Guid Id,
    Guid SourceRequirementId,
    string SourceRequirementCode,
    string SourceTitle,
    Guid TargetRequirementId,
    string TargetRequirementCode,
    string TargetTitle,
    RequirementLinkType LinkType,
    RequirementLinkStatus Status,
    DateTime CreatedAt);

public sealed record TraceabilityMatrixRow(
    Guid LinkId,
    string Source,
    RequirementType SourceType,
    RequirementStatus SourceStatus,
    RequirementLinkType LinkType,
    string Target,
    RequirementType TargetType,
    RequirementStatus TargetStatus,
    RequirementLinkStatus Status);

public sealed record ImpactNode(Guid RequirementId, string RequirementCode, string Title, RequirementStatus Status, int Depth);

public sealed record ImpactAnalysisResponse(Guid ChangedRequirementId, string ChangedRequirementCode, IReadOnlyList<ImpactNode> Impacted);

public sealed record CreateReviewRequest(Guid RequirementId, Guid ReviewerId);

public sealed record ReviewResponse(Guid Id, Guid RequirementId, string RequirementCode, Guid ReviewerId, string ReviewerName, ReviewStatus Status, DateTime CreatedAt, DateTime? CompletedAt);

public sealed record CreateReviewDecisionRequest(ReviewDecisionType Decision, string? Comment);

public sealed record CreateBaselineRequest(Guid ProjectId, string Name, string? Description);

public sealed record BaselineResponse(Guid Id, Guid ProjectId, string Name, string? Description, int ItemCount, DateTime CreatedAt);

public sealed record BaselineComparisonResponse(Guid BaselineId, int Added, int Modified, int Deleted, int StatusChanges);

public sealed record TestCaseResponse(Guid Id, Guid ProjectId, string TestCaseCode, string Title, string? Description, TestCaseType? TestType, string? TestMethod, string? ExpectedResult, TestCaseStatus Status, Guid? OwnerId, int LinkedRequirementCount, DateTime CreatedAt);

public sealed record CreateTestCaseRequest(Guid ProjectId, string Title, string? Description, TestCaseType? TestType, string? TestMethod, string? ExpectedResult, TestCaseStatus Status, Guid? OwnerId);

public sealed record LinkTestCaseRequest(Guid RequirementId, string LinkType);
