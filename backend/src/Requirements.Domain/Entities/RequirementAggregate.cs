using Requirements.Domain.Enums;

namespace Requirements.Domain.Entities;

public sealed class Requirement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ModuleId { get; set; }
    public RequirementModule? Module { get; set; }
    public Guid? ParentId { get; set; }
    public Requirement? Parent { get; set; }
    public string RequirementCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RequirementType Type { get; set; } = RequirementType.System;
    public RequirementStatus Status { get; set; } = RequirementStatus.Draft;
    public RequirementPriority Priority { get; set; } = RequirementPriority.Medium;
    public string? Criticality { get; set; }
    public VerificationMethod? VerificationMethod { get; set; }
    public string? Rationale { get; set; }
    public string? Source { get; set; }
    public Guid? OwnerId { get; set; }
    public User? Owner { get; set; }
    public Guid? AuthorId { get; set; }
    public User? Author { get; set; }
    public int Version { get; set; } = 1;
    public int OrderIndex { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public List<Requirement> Children { get; set; } = [];
    public List<RequirementVersion> Versions { get; set; } = [];
    public List<RequirementComment> Comments { get; set; } = [];
    public List<RequirementAttachment> Attachments { get; set; } = [];
    public List<RequirementLink> OutgoingLinks { get; set; } = [];
    public List<RequirementLink> IncomingLinks { get; set; } = [];
    public List<TestCaseRequirementLink> TestCaseLinks { get; set; } = [];
    public List<Review> Reviews { get; set; } = [];
}

public sealed class RequirementVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RequirementId { get; set; }
    public Requirement? Requirement { get; set; }
    public int Version { get; set; }
    public string SnapshotJson { get; set; } = "{}";
    public string? ChangeReason { get; set; }
    public Guid? ChangedBy { get; set; }
    public User? ChangedByUser { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public sealed class RequirementLink
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceRequirementId { get; set; }
    public Requirement? SourceRequirement { get; set; }
    public Guid TargetRequirementId { get; set; }
    public Requirement? TargetRequirement { get; set; }
    public RequirementLinkType LinkType { get; set; } = RequirementLinkType.Satisfies;
    public RequirementLinkStatus Status { get; set; } = RequirementLinkStatus.Valid;
    public Guid? CreatedBy { get; set; }
    public User? CreatedByUser { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class RequirementComment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RequirementId { get; set; }
    public Requirement? Requirement { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Comment { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class RequirementAttachment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RequirementId { get; set; }
    public Requirement? Requirement { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public Guid UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
