using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Requirements.Application.Abstractions;
using Requirements.Domain.Entities;
using Requirements.Domain.Enums;

namespace Requirements.Infrastructure.Persistence;

public sealed class DataSeeder(RequirementsDbContext db, IPasswordHasher passwordHasher)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (await db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var admin = new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FullName = "Admin User",
            Email = "admin@erm.local",
            PasswordHash = passwordHasher.Hash("Admin123!"),
            Role = UserRole.Admin,
            CreatedAt = now,
            IsActive = true
        };

        var reviewer = new User
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            FullName = "Review Lead",
            Email = "reviewer@erm.local",
            PasswordHash = passwordHasher.Hash("Reviewer123!"),
            Role = UserRole.Reviewer,
            CreatedAt = now,
            IsActive = true
        };

        var project = new Project
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Code = "ACB",
            Name = "Aircraft Control Board",
            Description = "Demo avionics control-board requirements project.",
            Customer = "Aerospace Systems",
            Status = ProjectStatus.Active,
            OwnerId = admin.Id,
            CreatedAt = now
        };

        var sysModule = new RequirementModule
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"),
            ProjectId = project.Id,
            Name = "SYS - System Requirements",
            Prefix = "SYS",
            Description = "System-level product requirements.",
            OwnerId = admin.Id,
            CreatedAt = now,
            CreatedBy = admin.Id
        };

        var hwModule = new RequirementModule
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"),
            ProjectId = project.Id,
            Name = "HW - Hardware Requirements",
            Prefix = "HW",
            Description = "Hardware derived requirements.",
            OwnerId = admin.Id,
            CreatedAt = now,
            CreatedBy = admin.Id
        };

        var swModule = new RequirementModule
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3"),
            ProjectId = project.Id,
            Name = "SW - Software Requirements",
            Prefix = "SW",
            Description = "Software control and communication requirements.",
            OwnerId = admin.Id,
            CreatedAt = now,
            CreatedBy = admin.Id
        };

        var sysReq1 = RequirementSeed(
            Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1"),
            sysModule.Id,
            null,
            "SYS-REQ-001",
            "Power Supply Input Voltage",
            "The system shall operate with an input voltage between 18 VDC and 32 VDC.",
            RequirementType.System,
            RequirementPriority.High,
            VerificationMethod.Test,
            admin.Id,
            1,
            RequirementStatus.Approved);

        var sysReq2 = RequirementSeed(
            Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc2"),
            sysModule.Id,
            null,
            "SYS-REQ-002",
            "Communication Interface",
            "The system shall exchange command and telemetry data over a CAN interface.",
            RequirementType.Interface,
            RequirementPriority.High,
            VerificationMethod.Test,
            admin.Id,
            2,
            RequirementStatus.InReview);

        var hwReq1 = RequirementSeed(
            Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc3"),
            hwModule.Id,
            sysReq1.Id,
            "HW-REQ-001",
            "Input Voltage Range",
            "The hardware shall tolerate continuous operation from 18 VDC to 32 VDC.",
            RequirementType.Hardware,
            RequirementPriority.High,
            VerificationMethod.Test,
            admin.Id,
            1,
            RequirementStatus.Approved);

        var hwReq2 = RequirementSeed(
            Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc4"),
            hwModule.Id,
            sysReq1.Id,
            "HW-REQ-002",
            "Reverse Polarity Protection",
            "The hardware shall prevent damage when input polarity is reversed for 60 seconds.",
            RequirementType.Hardware,
            RequirementPriority.Critical,
            VerificationMethod.Demonstration,
            admin.Id,
            2,
            RequirementStatus.Draft);

        var swReq1 = RequirementSeed(
            Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc5"),
            swModule.Id,
            sysReq2.Id,
            "SW-REQ-001",
            "CAN Communication",
            "The software shall transmit health status frames every 100 ms on the CAN bus.",
            RequirementType.Software,
            RequirementPriority.Medium,
            VerificationMethod.Test,
            admin.Id,
            1,
            RequirementStatus.InReview);

        var testCase = new TestCase
        {
            Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
            ProjectId = project.Id,
            TestCaseCode = "TC-001",
            Title = "Power Input Test",
            Description = "Validate operation at minimum, nominal, and maximum input voltage.",
            TestType = TestCaseType.SystemTest,
            TestMethod = "Bench test",
            ExpectedResult = "Unit remains operational and within current limits.",
            Status = TestCaseStatus.Ready,
            OwnerId = admin.Id,
            CreatedAt = now
        };

        var requirements = new[] { sysReq1, sysReq2, hwReq1, hwReq2, swReq1 };

        db.Users.AddRange(admin, reviewer);
        db.Projects.Add(project);
        db.ProjectMembers.AddRange(
            new ProjectMember { ProjectId = project.Id, UserId = admin.Id, Role = UserRole.ProjectManager },
            new ProjectMember { ProjectId = project.Id, UserId = reviewer.Id, Role = UserRole.Reviewer });
        db.RequirementModules.AddRange(sysModule, hwModule, swModule);
        db.Requirements.AddRange(requirements);
        db.RequirementLinks.AddRange(
            new RequirementLink { SourceRequirementId = sysReq1.Id, TargetRequirementId = hwReq1.Id, LinkType = RequirementLinkType.Satisfies, Status = RequirementLinkStatus.Valid, CreatedBy = admin.Id, CreatedAt = now },
            new RequirementLink { SourceRequirementId = sysReq1.Id, TargetRequirementId = hwReq2.Id, LinkType = RequirementLinkType.Satisfies, Status = RequirementLinkStatus.Valid, CreatedBy = admin.Id, CreatedAt = now },
            new RequirementLink { SourceRequirementId = sysReq2.Id, TargetRequirementId = swReq1.Id, LinkType = RequirementLinkType.Refines, Status = RequirementLinkStatus.Valid, CreatedBy = admin.Id, CreatedAt = now },
            new RequirementLink { SourceRequirementId = swReq1.Id, TargetRequirementId = sysReq2.Id, LinkType = RequirementLinkType.Verifies, Status = RequirementLinkStatus.Proposed, CreatedBy = admin.Id, CreatedAt = now });
        db.TestCases.Add(testCase);
        db.TestCaseRequirementLinks.Add(new TestCaseRequirementLink { TestCaseId = testCase.Id, RequirementId = sysReq1.Id, LinkType = "Verifies", CreatedAt = now });
        db.RequirementVersions.AddRange(requirements.Select(requirement => new RequirementVersion
        {
            RequirementId = requirement.Id,
            Version = requirement.Version,
            SnapshotJson = Snapshot(requirement),
            ChangeReason = "Seeded demo requirement.",
            ChangedBy = admin.Id,
            ChangedAt = now
        }));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static Requirement RequirementSeed(
        Guid id,
        Guid moduleId,
        Guid? parentId,
        string code,
        string title,
        string description,
        RequirementType type,
        RequirementPriority priority,
        VerificationMethod verification,
        Guid userId,
        int order,
        RequirementStatus status) =>
        new()
        {
            Id = id,
            ModuleId = moduleId,
            ParentId = parentId,
            RequirementCode = code,
            Title = title,
            Description = description,
            Type = type,
            Status = status,
            Priority = priority,
            Criticality = priority == RequirementPriority.Critical ? "Critical" : "Major",
            VerificationMethod = verification,
            Rationale = "Derived from customer and system engineering inputs.",
            Source = "Customer Specification V1.2",
            OwnerId = userId,
            AuthorId = userId,
            Version = 1,
            OrderIndex = order,
            CreatedAt = DateTime.UtcNow
        };

    private static string Snapshot(Requirement requirement) =>
        JsonSerializer.Serialize(new
        {
            requirement.Id,
            requirement.ModuleId,
            requirement.ParentId,
            requirement.RequirementCode,
            requirement.Title,
            requirement.Description,
            Type = requirement.Type.ToString(),
            Status = requirement.Status.ToString(),
            Priority = requirement.Priority.ToString(),
            VerificationMethod = requirement.VerificationMethod?.ToString(),
            requirement.Version
        }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
}
