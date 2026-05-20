using Requirements.Domain.Enums;

namespace Requirements.Domain.Entities;

public sealed class TestCase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string TestCaseCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TestCaseType? TestType { get; set; }
    public string? TestMethod { get; set; }
    public string? ExpectedResult { get; set; }
    public TestCaseStatus Status { get; set; } = TestCaseStatus.Draft;
    public Guid? OwnerId { get; set; }
    public User? Owner { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public List<TestCaseRequirementLink> RequirementLinks { get; set; } = [];
}

public sealed class TestCaseRequirementLink
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TestCaseId { get; set; }
    public TestCase? TestCase { get; set; }
    public Guid RequirementId { get; set; }
    public Requirement? Requirement { get; set; }
    public string LinkType { get; set; } = "Verifies";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
