using Microsoft.EntityFrameworkCore;
using Requirements.Application.Abstractions;
using Requirements.Domain.Entities;
using Requirements.Domain.Enums;

namespace Requirements.Infrastructure.Persistence;

public sealed class RequirementsDbContext(DbContextOptions<RequirementsDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<RequirementModule> RequirementModules => Set<RequirementModule>();
    public DbSet<Requirement> Requirements => Set<Requirement>();
    public DbSet<RequirementVersion> RequirementVersions => Set<RequirementVersion>();
    public DbSet<RequirementLink> RequirementLinks => Set<RequirementLink>();
    public DbSet<RequirementComment> RequirementComments => Set<RequirementComment>();
    public DbSet<RequirementAttachment> RequirementAttachments => Set<RequirementAttachment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewDecision> ReviewDecisions => Set<ReviewDecision>();
    public DbSet<Baseline> Baselines => Set<Baseline>();
    public DbSet<BaselineItem> BaselineItems => Set<BaselineItem>();
    public DbSet<TestCase> TestCases => Set<TestCase>();
    public DbSet<TestCaseRequirementLink> TestCaseRequirementLinks => Set<TestCaseRequirementLink>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.FullName).IsRequired();
            entity.Property(x => x.Email).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>().IsRequired();
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("projects");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).IsRequired();
            entity.Property(x => x.Code).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.ToTable("project_members");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ProjectId, x.UserId }).IsUnique();
            entity.Property(x => x.Role).HasConversion<string>().IsRequired();
            entity.HasOne(x => x.Project).WithMany(x => x.Members).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RequirementModule>(entity =>
        {
            entity.ToTable("requirement_modules");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ProjectId, x.Prefix }).IsUnique();
            entity.Property(x => x.Name).IsRequired();
            entity.Property(x => x.Prefix).IsRequired();
            entity.Property(x => x.NumberingFormat).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.HasOne(x => x.Project).WithMany(x => x.Modules).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Requirement>(entity =>
        {
            entity.ToTable("requirements");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.RequirementCode).IsUnique();
            entity.Property(x => x.RequirementCode).IsRequired();
            entity.Property(x => x.Title).IsRequired();
            entity.Property(x => x.Description).IsRequired();
            entity.Property(x => x.Type).HasConversion<string>().IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.Property(x => x.Priority).HasConversion<string>().IsRequired();
            entity.Property(x => x.VerificationMethod).HasConversion<string>();
            entity.HasOne(x => x.Module).WithMany(x => x.Requirements).HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Parent).WithMany(x => x.Children).HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RequirementVersion>(entity =>
        {
            entity.ToTable("requirement_versions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SnapshotJson).HasColumnType("jsonb").IsRequired();
            entity.HasIndex(x => new { x.RequirementId, x.Version });
            entity.HasOne(x => x.Requirement).WithMany(x => x.Versions).HasForeignKey(x => x.RequirementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.ChangedByUser).WithMany().HasForeignKey(x => x.ChangedBy).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RequirementLink>(entity =>
        {
            entity.ToTable("requirement_links");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.SourceRequirementId, x.TargetRequirementId, x.LinkType }).IsUnique();
            entity.Property(x => x.LinkType).HasConversion<string>().IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.HasOne(x => x.SourceRequirement).WithMany(x => x.OutgoingLinks).HasForeignKey(x => x.SourceRequirementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.TargetRequirement).WithMany(x => x.IncomingLinks).HasForeignKey(x => x.TargetRequirementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RequirementComment>(entity =>
        {
            entity.ToTable("requirement_comments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Comment).IsRequired();
            entity.HasOne(x => x.Requirement).WithMany(x => x.Comments).HasForeignKey(x => x.RequirementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RequirementAttachment>(entity =>
        {
            entity.ToTable("requirement_attachments");
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Requirement).WithMany(x => x.Attachments).HasForeignKey(x => x.RequirementId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("reviews");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.HasOne(x => x.Requirement).WithMany(x => x.Reviews).HasForeignKey(x => x.RequirementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.RequestedByUser).WithMany().HasForeignKey(x => x.RequestedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Reviewer).WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ReviewDecision>(entity =>
        {
            entity.ToTable("review_decisions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Decision).HasConversion<string>().IsRequired();
            entity.HasOne(x => x.Review).WithMany(x => x.Decisions).HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Reviewer).WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Baseline>(entity =>
        {
            entity.ToTable("baselines");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired();
            entity.HasOne(x => x.Project).WithMany(x => x.Baselines).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BaselineItem>(entity =>
        {
            entity.ToTable("baseline_items");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.BaselineId, x.RequirementId }).IsUnique();
            entity.HasOne(x => x.Baseline).WithMany(x => x.Items).HasForeignKey(x => x.BaselineId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Requirement).WithMany().HasForeignKey(x => x.RequirementId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.RequirementVersion).WithMany().HasForeignKey(x => x.RequirementVersionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TestCase>(entity =>
        {
            entity.ToTable("test_cases");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ProjectId, x.TestCaseCode }).IsUnique();
            entity.Property(x => x.TestCaseCode).IsRequired();
            entity.Property(x => x.Title).IsRequired();
            entity.Property(x => x.TestType).HasConversion<string>();
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.HasOne(x => x.Project).WithMany(x => x.TestCases).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<TestCaseRequirementLink>(entity =>
        {
            entity.ToTable("test_case_requirement_links");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.TestCaseId, x.RequirementId }).IsUnique();
            entity.HasOne(x => x.TestCase).WithMany(x => x.RequirementLinks).HasForeignKey(x => x.TestCaseId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Requirement).WithMany(x => x.TestCaseLinks).HasForeignKey(x => x.RequirementId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("audit_logs");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).IsRequired();
            entity.Property(x => x.Action).IsRequired();
            entity.Property(x => x.OldValue).HasColumnType("jsonb");
            entity.Property(x => x.NewValue).HasColumnType("jsonb");
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
