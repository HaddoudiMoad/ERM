using Requirements.Domain.Enums;

namespace Requirements.Domain.Entities;

public sealed class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Customer { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public Guid? OwnerId { get; set; }
    public User? Owner { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public List<ProjectMember> Members { get; set; } = [];
    public List<RequirementModule> Modules { get; set; } = [];
    public List<TestCase> TestCases { get; set; } = [];
    public List<Baseline> Baselines { get; set; } = [];
}

public sealed class ProjectMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public UserRole Role { get; set; } = UserRole.Viewer;
}

public sealed class RequirementModule
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string NumberingFormat { get; set; } = "{PREFIX}-REQ-{000}";
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public Guid? OwnerId { get; set; }
    public User? Owner { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public List<Requirement> Requirements { get; set; } = [];
}
