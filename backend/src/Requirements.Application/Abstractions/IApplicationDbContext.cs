using Microsoft.EntityFrameworkCore;
using Requirements.Domain.Entities;

namespace Requirements.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Project> Projects { get; }
    DbSet<ProjectMember> ProjectMembers { get; }
    DbSet<RequirementModule> RequirementModules { get; }
    DbSet<Requirement> Requirements { get; }
    DbSet<RequirementVersion> RequirementVersions { get; }
    DbSet<RequirementLink> RequirementLinks { get; }
    DbSet<RequirementComment> RequirementComments { get; }
    DbSet<RequirementAttachment> RequirementAttachments { get; }
    DbSet<Review> Reviews { get; }
    DbSet<ReviewDecision> ReviewDecisions { get; }
    DbSet<Baseline> Baselines { get; }
    DbSet<BaselineItem> BaselineItems { get; }
    DbSet<TestCase> TestCases { get; }
    DbSet<TestCaseRequirementLink> TestCaseRequirementLinks { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
