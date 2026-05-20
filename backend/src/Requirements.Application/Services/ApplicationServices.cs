using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Requirements.Application.Abstractions;
using Requirements.Domain.Entities;
using Requirements.Domain.Enums;

namespace Requirements.Application.Services;

public sealed partial class AuthService(IApplicationDbContext db, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
    : IAuthService
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email.ToLower() == email && x.IsActive, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var exists = await db.Users.AnyAsync(x => x.Email.ToLower() == email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            Role = request.Role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return CreateAuthResponse(user);
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        var token = jwtTokenService.CreateToken(user.Id, user.Email, user.Role);
        return new AuthResponse(token, new UserResponse(user.Id, user.FullName, user.Email, user.Role));
    }
}

public sealed class DashboardService(IApplicationDbContext db) : IDashboardService
{
    public async Task<DashboardResponse> GetAsync(CancellationToken cancellationToken)
    {
        var requirements = await db.Requirements
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => new { x.Id, x.Status, x.Type, x.Priority })
            .ToListAsync(cancellationToken);

        var links = await db.RequirementLinks
            .AsNoTracking()
            .Select(x => new { x.SourceRequirementId, x.TargetRequirementId })
            .ToListAsync(cancellationToken);

        var verifiedRequirementIds = await db.TestCaseRequirementLinks
            .AsNoTracking()
            .Select(x => x.RequirementId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var requirementIds = requirements.Select(x => x.Id).ToHashSet();
        var linkedRequirementIds = links
            .SelectMany(x => new[] { x.SourceRequirementId, x.TargetRequirementId })
            .ToHashSet();

        var recentChanges = await db.RequirementVersions
            .AsNoTracking()
            .Include(x => x.Requirement)
            .Include(x => x.ChangedByUser)
            .OrderByDescending(x => x.ChangedAt)
            .Take(8)
            .Select(x => new RequirementHistoryItem(
                x.Id,
                x.RequirementId,
                x.Requirement != null ? x.Requirement.RequirementCode : string.Empty,
                x.Version,
                x.ChangeReason,
                x.ChangedByUser != null ? x.ChangedByUser.FullName : null,
                x.ChangedAt))
            .ToListAsync(cancellationToken);

        var totalRequirements = requirements.Count;
        var traced = requirementIds.Count(linkedRequirementIds.Contains);
        var verified = requirementIds.Count(verifiedRequirementIds.Contains);

        return new DashboardResponse(
            await db.Projects.CountAsync(cancellationToken),
            totalRequirements,
            requirements.Count(x => x.Status == RequirementStatus.Approved),
            requirements.Count(x => x.Status == RequirementStatus.InReview),
            requirementIds.Count(x => !linkedRequirementIds.Contains(x)),
            requirementIds.Count(x => !verifiedRequirementIds.Contains(x)),
            Percent(traced, totalRequirements),
            Percent(verified, totalRequirements),
            requirements.GroupBy(x => x.Status).Select(x => new DashboardBucket(x.Key.ToString(), x.Count())).OrderBy(x => x.Name).ToList(),
            requirements.GroupBy(x => x.Type).Select(x => new DashboardBucket(x.Key.ToString(), x.Count())).OrderBy(x => x.Name).ToList(),
            requirements.GroupBy(x => x.Priority).Select(x => new DashboardBucket(x.Key.ToString(), x.Count())).OrderBy(x => x.Name).ToList(),
            recentChanges);
    }

    private static decimal Percent(int part, int total) => total == 0 ? 0 : Math.Round(part * 100m / total, 1);
}

public sealed class ProjectService(IApplicationDbContext db) : IProjectService
{
    public async Task<IReadOnlyList<ProjectResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var projects = await db.Projects
            .AsNoTracking()
            .Include(x => x.Owner)
            .Include(x => x.Modules)
                .ThenInclude(x => x.Requirements)
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return projects.Select(MapProject).ToList();
    }

    public async Task<ProjectResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var project = await db.Projects
            .AsNoTracking()
            .Include(x => x.Owner)
            .Include(x => x.Modules)
                .ThenInclude(x => x.Requirements)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        return project is null ? throw NotFound("Project", id) : MapProject(project);
    }

    public async Task<ProjectResponse> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken)
    {
        var project = new Project
        {
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description,
            Customer = request.Customer,
            Status = request.Status,
            OwnerId = request.OwnerId,
            CreatedAt = DateTime.UtcNow
        };

        db.Projects.Add(project);
        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(project.Id, cancellationToken);
    }

    public async Task<ProjectResponse> UpdateAsync(Guid id, UpdateProjectRequest request, CancellationToken cancellationToken)
    {
        var project = await db.Projects.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (project is null)
        {
            throw NotFound("Project", id);
        }

        project.Code = request.Code.Trim().ToUpperInvariant();
        project.Name = request.Name.Trim();
        project.Description = request.Description;
        project.Customer = request.Customer;
        project.Status = request.Status;
        project.OwnerId = request.OwnerId;
        project.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var project = await db.Projects.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (project is null)
        {
            return;
        }

        db.Projects.Remove(project);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static ProjectResponse MapProject(Project project) =>
        new(
            project.Id,
            project.Code,
            project.Name,
            project.Description,
            project.Customer,
            project.Status,
            project.OwnerId,
            project.Owner?.FullName,
            project.Modules.Count,
            project.Modules.SelectMany(x => x.Requirements).Count(x => !x.IsDeleted),
            project.CreatedAt,
            project.UpdatedAt);

    private static InvalidOperationException NotFound(string entity, Guid id) => new($"{entity} '{id}' was not found.");
}

public sealed class ModuleService(IApplicationDbContext db) : IModuleService
{
    public async Task<IReadOnlyList<ModuleResponse>> GetAllAsync(Guid? projectId, CancellationToken cancellationToken)
    {
        var query = db.RequirementModules
            .AsNoTracking()
            .Include(x => x.Owner)
            .Include(x => x.Requirements)
            .AsQueryable();

        if (projectId.HasValue)
        {
            query = query.Where(x => x.ProjectId == projectId);
        }

        var modules = await query.OrderBy(x => x.Prefix).ToListAsync(cancellationToken);
        return modules.Select(MapModule).ToList();
    }

    public async Task<ModuleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var module = await db.RequirementModules
            .AsNoTracking()
            .Include(x => x.Owner)
            .Include(x => x.Requirements)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        return module is null ? throw NotFound("Module", id) : MapModule(module);
    }

    public async Task<ModuleResponse> CreateAsync(CreateModuleRequest request, CancellationToken cancellationToken)
    {
        var projectExists = await db.Projects.AnyAsync(x => x.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
        {
            throw NotFound("Project", request.ProjectId);
        }

        var module = new RequirementModule
        {
            ProjectId = request.ProjectId,
            Name = request.Name.Trim(),
            Prefix = request.Prefix.Trim().ToUpperInvariant(),
            Description = request.Description,
            NumberingFormat = string.IsNullOrWhiteSpace(request.NumberingFormat) ? "{PREFIX}-REQ-{000}" : request.NumberingFormat,
            Status = request.Status,
            OwnerId = request.OwnerId,
            CreatedAt = DateTime.UtcNow
        };

        db.RequirementModules.Add(module);
        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(module.Id, cancellationToken);
    }

    public async Task<ModuleResponse> UpdateAsync(Guid id, UpdateModuleRequest request, CancellationToken cancellationToken)
    {
        var module = await db.RequirementModules.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (module is null)
        {
            throw NotFound("Module", id);
        }

        module.Name = request.Name.Trim();
        module.Prefix = request.Prefix.Trim().ToUpperInvariant();
        module.Description = request.Description;
        module.NumberingFormat = string.IsNullOrWhiteSpace(request.NumberingFormat) ? module.NumberingFormat : request.NumberingFormat;
        module.Status = request.Status;
        module.OwnerId = request.OwnerId;

        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var module = await db.RequirementModules.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (module is null)
        {
            return;
        }

        db.RequirementModules.Remove(module);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static ModuleResponse MapModule(RequirementModule module) =>
        new(
            module.Id,
            module.ProjectId,
            module.Name,
            module.Prefix,
            module.Description,
            module.NumberingFormat,
            module.Status,
            module.OwnerId,
            module.Owner?.FullName,
            module.Requirements.Count(x => !x.IsDeleted),
            module.CreatedAt);

    private static InvalidOperationException NotFound(string entity, Guid id) => new($"{entity} '{id}' was not found.");
}

public sealed partial class RequirementService(IApplicationDbContext db, ICurrentUser currentUser) : IRequirementService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<RequirementResponse>> GetAllAsync(Guid? moduleId, string? search, CancellationToken cancellationToken)
    {
        var query = db.Requirements
            .AsNoTracking()
            .Include(x => x.Owner)
            .Include(x => x.Author)
            .Include(x => x.OutgoingLinks)
            .Include(x => x.IncomingLinks)
            .Include(x => x.TestCaseLinks)
            .Where(x => !x.IsDeleted)
            .AsQueryable();

        if (moduleId.HasValue)
        {
            query = query.Where(x => x.ModuleId == moduleId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.RequirementCode.ToLower().Contains(term) ||
                x.Title.ToLower().Contains(term) ||
                x.Description.ToLower().Contains(term));
        }

        var requirements = await query
            .OrderBy(x => x.RequirementCode)
            .ThenBy(x => x.OrderIndex)
            .ToListAsync(cancellationToken);

        return requirements.Select(MapRequirement).ToList();
    }

    public async Task<RequirementResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var requirement = await db.Requirements
            .AsNoTracking()
            .Include(x => x.Owner)
            .Include(x => x.Author)
            .Include(x => x.OutgoingLinks)
            .Include(x => x.IncomingLinks)
            .Include(x => x.TestCaseLinks)
            .SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

        return requirement is null ? throw NotFound("Requirement", id) : MapRequirement(requirement);
    }

    public async Task<IReadOnlyList<RequirementTreeNode>> GetTreeAsync(Guid moduleId, CancellationToken cancellationToken)
    {
        var requirements = await db.Requirements
            .AsNoTracking()
            .Where(x => x.ModuleId == moduleId && !x.IsDeleted)
            .OrderBy(x => x.OrderIndex)
            .ToListAsync(cancellationToken);

        RequirementTreeNode Build(Requirement requirement)
        {
            var children = requirements
                .Where(x => x.ParentId == requirement.Id)
                .OrderBy(x => x.OrderIndex)
                .Select(Build)
                .ToList();

            return new RequirementTreeNode(
                requirement.Id,
                requirement.ModuleId,
                requirement.ParentId,
                requirement.RequirementCode,
                requirement.Title,
                requirement.Type,
                requirement.Status,
                requirement.Priority,
                requirement.OrderIndex,
                children);
        }

        return requirements
            .Where(x => x.ParentId is null)
            .OrderBy(x => x.OrderIndex)
            .Select(Build)
            .ToList();
    }

    public async Task<RequirementResponse> CreateAsync(CreateRequirementRequest request, CancellationToken cancellationToken)
    {
        ValidateRequirementText(request.Title, request.Description);

        var module = await db.RequirementModules.SingleOrDefaultAsync(x => x.Id == request.ModuleId, cancellationToken);
        if (module is null)
        {
            throw NotFound("Module", request.ModuleId);
        }

        if (request.ParentId.HasValue)
        {
            var parentExists = await db.Requirements.AnyAsync(x => x.Id == request.ParentId && x.ModuleId == request.ModuleId && !x.IsDeleted, cancellationToken);
            if (!parentExists)
            {
                throw new InvalidOperationException("Parent requirement must exist in the same module.");
            }
        }

        var nextOrder = await db.Requirements
            .Where(x => x.ModuleId == request.ModuleId && x.ParentId == request.ParentId && !x.IsDeleted)
            .Select(x => (int?)x.OrderIndex)
            .MaxAsync(cancellationToken) ?? 0;

        var requirement = new Requirement
        {
            ModuleId = request.ModuleId,
            ParentId = request.ParentId,
            RequirementCode = await GenerateRequirementCodeAsync(module.Id, module.Prefix, cancellationToken),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Type = request.Type,
            Priority = request.Priority,
            Criticality = request.Criticality,
            VerificationMethod = request.VerificationMethod,
            Rationale = request.Rationale,
            Source = request.Source,
            OwnerId = request.OwnerId,
            AuthorId = currentUser.UserId,
            Version = 1,
            OrderIndex = nextOrder + 1,
            CreatedAt = DateTime.UtcNow
        };

        db.Requirements.Add(requirement);
        db.RequirementVersions.Add(CreateVersion(requirement, "Initial requirement created."));
        db.AuditLogs.Add(CreateAudit("Requirement", requirement.Id, "Created", null, Snapshot(requirement)));

        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(requirement.Id, cancellationToken);
    }

    public async Task<RequirementResponse> UpdateAsync(Guid id, UpdateRequirementRequest request, CancellationToken cancellationToken)
    {
        ValidateRequirementText(request.Title, request.Description);

        var requirement = await db.Requirements.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (requirement is null)
        {
            throw NotFound("Requirement", id);
        }

        if (request.ParentId == id)
        {
            throw new InvalidOperationException("A requirement cannot be its own parent.");
        }

        var oldSnapshot = Snapshot(requirement);

        requirement.ParentId = request.ParentId;
        requirement.Title = request.Title.Trim();
        requirement.Description = request.Description.Trim();
        requirement.Type = request.Type;
        requirement.Status = request.Status;
        requirement.Priority = request.Priority;
        requirement.Criticality = request.Criticality;
        requirement.VerificationMethod = request.VerificationMethod;
        requirement.Rationale = request.Rationale;
        requirement.Source = request.Source;
        requirement.OwnerId = request.OwnerId;
        requirement.OrderIndex = request.OrderIndex;
        requirement.Version += 1;
        requirement.UpdatedAt = DateTime.UtcNow;

        db.RequirementVersions.Add(CreateVersion(requirement, request.ChangeReason ?? "Requirement updated."));
        db.AuditLogs.Add(CreateAudit("Requirement", requirement.Id, "Updated", oldSnapshot, Snapshot(requirement)));

        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<RequirementResponse> ApproveAsync(Guid id, string? comment, CancellationToken cancellationToken)
    {
        if (currentUser.Role is not (UserRole.Admin or UserRole.ProjectManager or UserRole.Reviewer))
        {
            throw new UnauthorizedAccessException("Only reviewers, project managers, or admins can approve requirements.");
        }

        var requirement = await db.Requirements
            .Include(x => x.Comments)
            .SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

        if (requirement is null)
        {
            throw NotFound("Requirement", id);
        }

        ValidateRequirementText(requirement.Title, requirement.Description);
        if (requirement.VerificationMethod is null)
        {
            throw new InvalidOperationException("A requirement cannot be approved without a verification method.");
        }

        if (requirement.Comments.Any(x => !x.IsResolved))
        {
            throw new InvalidOperationException("A requirement cannot be approved while it has unresolved comments.");
        }

        var oldSnapshot = Snapshot(requirement);
        requirement.Status = RequirementStatus.Approved;
        requirement.Version += 1;
        requirement.UpdatedAt = DateTime.UtcNow;

        db.RequirementVersions.Add(CreateVersion(requirement, comment ?? "Requirement approved."));
        db.AuditLogs.Add(CreateAudit("Requirement", requirement.Id, "Approved", oldSnapshot, Snapshot(requirement)));

        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var requirement = await db.Requirements.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (requirement is null)
        {
            return;
        }

        var oldSnapshot = Snapshot(requirement);
        requirement.IsDeleted = true;
        requirement.Status = RequirementStatus.Obsolete;
        requirement.UpdatedAt = DateTime.UtcNow;
        db.AuditLogs.Add(CreateAudit("Requirement", requirement.Id, "Deleted", oldSnapshot, Snapshot(requirement)));

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RequirementHistoryItem>> GetHistoryAsync(Guid id, CancellationToken cancellationToken)
    {
        var exists = await db.Requirements.AnyAsync(x => x.Id == id, cancellationToken);
        if (!exists)
        {
            throw NotFound("Requirement", id);
        }

        return await db.RequirementVersions
            .AsNoTracking()
            .Include(x => x.Requirement)
            .Include(x => x.ChangedByUser)
            .Where(x => x.RequirementId == id)
            .OrderByDescending(x => x.Version)
            .Select(x => new RequirementHistoryItem(
                x.Id,
                x.RequirementId,
                x.Requirement != null ? x.Requirement.RequirementCode : string.Empty,
                x.Version,
                x.ChangeReason,
                x.ChangedByUser != null ? x.ChangedByUser.FullName : null,
                x.ChangedAt))
            .ToListAsync(cancellationToken);
    }

    private async Task<string> GenerateRequirementCodeAsync(Guid moduleId, string prefix, CancellationToken cancellationToken)
    {
        var codes = await db.Requirements
            .AsNoTracking()
            .Where(x => x.ModuleId == moduleId)
            .Select(x => x.RequirementCode)
            .ToListAsync(cancellationToken);

        var max = codes
            .Select(code => RequirementNumberRegex().Match(code))
            .Where(match => match.Success)
            .Select(match => int.Parse(match.Value))
            .DefaultIfEmpty(0)
            .Max();

        return $"{prefix}-REQ-{max + 1:000}";
    }

    private static RequirementResponse MapRequirement(Requirement requirement) =>
        new(
            requirement.Id,
            requirement.ModuleId,
            requirement.ParentId,
            requirement.RequirementCode,
            requirement.Title,
            requirement.Description,
            requirement.Type,
            requirement.Status,
            requirement.Priority,
            requirement.Criticality,
            requirement.VerificationMethod,
            requirement.Rationale,
            requirement.Source,
            requirement.OwnerId,
            requirement.Owner?.FullName,
            requirement.AuthorId,
            requirement.Author?.FullName,
            requirement.Version,
            requirement.OrderIndex,
            requirement.CreatedAt,
            requirement.UpdatedAt,
            requirement.OutgoingLinks.Count + requirement.IncomingLinks.Count,
            requirement.TestCaseLinks.Count);

    private RequirementVersion CreateVersion(Requirement requirement, string changeReason) =>
        new()
        {
            RequirementId = requirement.Id,
            Version = requirement.Version,
            SnapshotJson = Snapshot(requirement),
            ChangeReason = changeReason,
            ChangedBy = currentUser.UserId,
            ChangedAt = DateTime.UtcNow
        };

    private AuditLog CreateAudit(string entityType, Guid entityId, string action, string? oldValue, string? newValue) =>
        new()
        {
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            OldValue = oldValue,
            NewValue = newValue,
            UserId = currentUser.UserId,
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
            requirement.Criticality,
            VerificationMethod = requirement.VerificationMethod?.ToString(),
            requirement.Rationale,
            requirement.Source,
            requirement.OwnerId,
            requirement.AuthorId,
            requirement.Version,
            requirement.OrderIndex
        }, JsonOptions);

    private static void ValidateRequirementText(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidOperationException("Requirement title is required.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new InvalidOperationException("Requirement description is required.");
        }
    }

    private static InvalidOperationException NotFound(string entity, Guid id) => new($"{entity} '{id}' was not found.");

    [GeneratedRegex(@"\d+$")]
    private static partial Regex RequirementNumberRegex();
}

public sealed class TraceabilityService(IApplicationDbContext db, ICurrentUser currentUser) : ITraceabilityService
{
    public async Task<IReadOnlyList<RequirementLinkResponse>> GetLinksAsync(Guid? requirementId, CancellationToken cancellationToken)
    {
        var query = LinkQuery();
        if (requirementId.HasValue)
        {
            query = query.Where(x => x.SourceRequirementId == requirementId || x.TargetRequirementId == requirementId);
        }

        var links = await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        return links.Select(MapLink).ToList();
    }

    public async Task<RequirementLinkResponse> CreateLinkAsync(CreateRequirementLinkRequest request, CancellationToken cancellationToken)
    {
        if (request.SourceRequirementId == request.TargetRequirementId)
        {
            throw new InvalidOperationException("A requirement cannot be linked to itself.");
        }

        var sourceExists = await db.Requirements.AnyAsync(x => x.Id == request.SourceRequirementId && !x.IsDeleted, cancellationToken);
        var targetExists = await db.Requirements.AnyAsync(x => x.Id == request.TargetRequirementId && !x.IsDeleted, cancellationToken);
        if (!sourceExists || !targetExists)
        {
            throw new InvalidOperationException("Both source and target requirements must exist.");
        }

        var duplicate = await db.RequirementLinks.AnyAsync(x =>
            x.SourceRequirementId == request.SourceRequirementId &&
            x.TargetRequirementId == request.TargetRequirementId &&
            x.LinkType == request.LinkType,
            cancellationToken);

        if (duplicate)
        {
            throw new InvalidOperationException("This traceability link already exists.");
        }

        var link = new RequirementLink
        {
            SourceRequirementId = request.SourceRequirementId,
            TargetRequirementId = request.TargetRequirementId,
            LinkType = request.LinkType,
            Status = request.Status,
            CreatedBy = currentUser.UserId,
            CreatedAt = DateTime.UtcNow
        };

        db.RequirementLinks.Add(link);
        await db.SaveChangesAsync(cancellationToken);

        var created = await LinkQuery().SingleAsync(x => x.Id == link.Id, cancellationToken);
        return MapLink(created);
    }

    public async Task DeleteLinkAsync(Guid id, CancellationToken cancellationToken)
    {
        var link = await db.RequirementLinks.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null)
        {
            return;
        }

        db.RequirementLinks.Remove(link);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TraceabilityMatrixRow>> GetMatrixAsync(Guid? projectId, RequirementLinkType? linkType, RequirementLinkStatus? status, CancellationToken cancellationToken)
    {
        var query = db.RequirementLinks
            .AsNoTracking()
            .Include(x => x.SourceRequirement)
                .ThenInclude(x => x!.Module)
            .Include(x => x.TargetRequirement)
                .ThenInclude(x => x!.Module)
            .Where(x => x.SourceRequirement != null && x.TargetRequirement != null)
            .AsQueryable();

        if (projectId.HasValue)
        {
            query = query.Where(x =>
                x.SourceRequirement!.Module!.ProjectId == projectId ||
                x.TargetRequirement!.Module!.ProjectId == projectId);
        }

        if (linkType.HasValue)
        {
            query = query.Where(x => x.LinkType == linkType);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status);
        }

        var links = await query.OrderBy(x => x.SourceRequirement!.RequirementCode).ToListAsync(cancellationToken);
        return links.Select(x => new TraceabilityMatrixRow(
            x.Id,
            x.SourceRequirement!.RequirementCode,
            x.SourceRequirement.Type,
            x.SourceRequirement.Status,
            x.LinkType,
            x.TargetRequirement!.RequirementCode,
            x.TargetRequirement.Type,
            x.TargetRequirement.Status,
            x.Status)).ToList();
    }

    public async Task<ImpactAnalysisResponse> GetImpactAsync(Guid requirementId, CancellationToken cancellationToken)
    {
        var changed = await db.Requirements.AsNoTracking().SingleOrDefaultAsync(x => x.Id == requirementId && !x.IsDeleted, cancellationToken);
        if (changed is null)
        {
            throw new InvalidOperationException($"Requirement '{requirementId}' was not found.");
        }

        var links = await db.RequirementLinks.AsNoTracking().ToListAsync(cancellationToken);
        var requirements = await db.Requirements
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var impacted = new List<ImpactNode>();
        var visited = new HashSet<Guid> { requirementId };
        var queue = new Queue<(Guid Id, int Depth)>();
        queue.Enqueue((requirementId, 0));

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var neighbors = links
                .Where(x => x.SourceRequirementId == current.Id || x.TargetRequirementId == current.Id)
                .Select(x => x.SourceRequirementId == current.Id ? x.TargetRequirementId : x.SourceRequirementId);

            foreach (var neighborId in neighbors)
            {
                if (!visited.Add(neighborId) || !requirements.TryGetValue(neighborId, out var requirement))
                {
                    continue;
                }

                var depth = current.Depth + 1;
                impacted.Add(new ImpactNode(requirement.Id, requirement.RequirementCode, requirement.Title, requirement.Status, depth));
                queue.Enqueue((neighborId, depth));
            }
        }

        return new ImpactAnalysisResponse(changed.Id, changed.RequirementCode, impacted.OrderBy(x => x.Depth).ThenBy(x => x.RequirementCode).ToList());
    }

    private IQueryable<RequirementLink> LinkQuery() =>
        db.RequirementLinks
            .AsNoTracking()
            .Include(x => x.SourceRequirement)
            .Include(x => x.TargetRequirement);

    private static RequirementLinkResponse MapLink(RequirementLink link) =>
        new(
            link.Id,
            link.SourceRequirementId,
            link.SourceRequirement?.RequirementCode ?? string.Empty,
            link.SourceRequirement?.Title ?? string.Empty,
            link.TargetRequirementId,
            link.TargetRequirement?.RequirementCode ?? string.Empty,
            link.TargetRequirement?.Title ?? string.Empty,
            link.LinkType,
            link.Status,
            link.CreatedAt);
}

public sealed class ReviewService(IApplicationDbContext db, ICurrentUser currentUser) : IReviewService
{
    public async Task<IReadOnlyList<ReviewResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var reviews = await ReviewQuery().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        return reviews.Select(MapReview).ToList();
    }

    public async Task<ReviewResponse> CreateAsync(CreateReviewRequest request, CancellationToken cancellationToken)
    {
        var requirement = await db.Requirements.SingleOrDefaultAsync(x => x.Id == request.RequirementId && !x.IsDeleted, cancellationToken);
        if (requirement is null)
        {
            throw new InvalidOperationException("Requirement was not found.");
        }

        var reviewerExists = await db.Users.AnyAsync(x => x.Id == request.ReviewerId && x.IsActive, cancellationToken);
        if (!reviewerExists)
        {
            throw new InvalidOperationException("Reviewer was not found.");
        }

        requirement.Status = RequirementStatus.InReview;
        requirement.UpdatedAt = DateTime.UtcNow;

        var review = new Review
        {
            RequirementId = request.RequirementId,
            RequestedBy = currentUser.UserId ?? Guid.Empty,
            ReviewerId = request.ReviewerId,
            Status = ReviewStatus.Requested,
            CreatedAt = DateTime.UtcNow
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync(cancellationToken);

        var created = await ReviewQuery().SingleAsync(x => x.Id == review.Id, cancellationToken);
        return MapReview(created);
    }

    public async Task<ReviewResponse> DecideAsync(Guid id, CreateReviewDecisionRequest request, CancellationToken cancellationToken)
    {
        var review = await db.Reviews.Include(x => x.Requirement).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (review is null || review.Requirement is null)
        {
            throw new InvalidOperationException("Review was not found.");
        }

        var decision = new ReviewDecision
        {
            ReviewId = id,
            ReviewerId = currentUser.UserId ?? review.ReviewerId,
            Decision = request.Decision,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        review.Status = request.Decision switch
        {
            ReviewDecisionType.Approved => ReviewStatus.Approved,
            ReviewDecisionType.Rejected => ReviewStatus.Rejected,
            ReviewDecisionType.NeedsModification => ReviewStatus.NeedsModification,
            _ => review.Status
        };
        review.CompletedAt = DateTime.UtcNow;
        review.Requirement.Status = request.Decision switch
        {
            ReviewDecisionType.Approved => RequirementStatus.Approved,
            ReviewDecisionType.Rejected => RequirementStatus.Rejected,
            ReviewDecisionType.NeedsModification => RequirementStatus.Changed,
            _ => review.Requirement.Status
        };
        review.Requirement.UpdatedAt = DateTime.UtcNow;

        db.ReviewDecisions.Add(decision);
        await db.SaveChangesAsync(cancellationToken);

        var updated = await ReviewQuery().SingleAsync(x => x.Id == id, cancellationToken);
        return MapReview(updated);
    }

    private IQueryable<Review> ReviewQuery() =>
        db.Reviews
            .AsNoTracking()
            .Include(x => x.Requirement)
            .Include(x => x.Reviewer);

    private static ReviewResponse MapReview(Review review) =>
        new(
            review.Id,
            review.RequirementId,
            review.Requirement?.RequirementCode ?? string.Empty,
            review.ReviewerId,
            review.Reviewer?.FullName ?? string.Empty,
            review.Status,
            review.CreatedAt,
            review.CompletedAt);
}

public sealed class BaselineService(IApplicationDbContext db, ICurrentUser currentUser) : IBaselineService
{
    public async Task<IReadOnlyList<BaselineResponse>> GetAllAsync(Guid? projectId, CancellationToken cancellationToken)
    {
        var query = db.Baselines.AsNoTracking().Include(x => x.Items).AsQueryable();
        if (projectId.HasValue)
        {
            query = query.Where(x => x.ProjectId == projectId);
        }

        var baselines = await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        return baselines.Select(MapBaseline).ToList();
    }

    public async Task<BaselineResponse> CreateAsync(CreateBaselineRequest request, CancellationToken cancellationToken)
    {
        var projectExists = await db.Projects.AnyAsync(x => x.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
        {
            throw new InvalidOperationException("Project was not found.");
        }

        var requirements = await db.Requirements
            .Where(x => x.Module != null && x.Module.ProjectId == request.ProjectId && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var baseline = new Baseline
        {
            ProjectId = request.ProjectId,
            Name = request.Name.Trim(),
            Description = request.Description,
            CreatedBy = currentUser.UserId ?? Guid.Empty,
            CreatedAt = DateTime.UtcNow
        };

        db.Baselines.Add(baseline);

        foreach (var requirement in requirements)
        {
            var version = await db.RequirementVersions
                .Where(x => x.RequirementId == requirement.Id && x.Version == requirement.Version)
                .OrderByDescending(x => x.ChangedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (version is null)
            {
                version = new RequirementVersion
                {
                    RequirementId = requirement.Id,
                    Version = requirement.Version,
                    SnapshotJson = JsonSerializer.Serialize(requirement),
                    ChangeReason = "Captured for baseline.",
                    ChangedBy = currentUser.UserId,
                    ChangedAt = DateTime.UtcNow
                };
                db.RequirementVersions.Add(version);
            }

            db.BaselineItems.Add(new BaselineItem
            {
                BaselineId = baseline.Id,
                RequirementId = requirement.Id,
                RequirementVersionId = version.Id
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        var created = await db.Baselines.AsNoTracking().Include(x => x.Items).SingleAsync(x => x.Id == baseline.Id, cancellationToken);
        return MapBaseline(created);
    }

    public async Task<BaselineComparisonResponse> CompareAsync(Guid id, CancellationToken cancellationToken)
    {
        var baseline = await db.Baselines
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.RequirementVersion)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (baseline is null)
        {
            throw new InvalidOperationException("Baseline was not found.");
        }

        var currentRequirements = await db.Requirements
            .AsNoTracking()
            .Where(x => x.Module != null && x.Module.ProjectId == baseline.ProjectId)
            .ToListAsync(cancellationToken);

        var baselineRequirementIds = baseline.Items.Select(x => x.RequirementId).ToHashSet();
        var currentRequirementIds = currentRequirements.Where(x => !x.IsDeleted).Select(x => x.Id).ToHashSet();

        var added = currentRequirementIds.Count(x => !baselineRequirementIds.Contains(x));
        var deleted = baselineRequirementIds.Count(x => currentRequirements.All(r => r.Id != x || r.IsDeleted));
        var modified = baseline.Items.Count(item =>
        {
            var current = currentRequirements.SingleOrDefault(x => x.Id == item.RequirementId);
            return current is not null && item.RequirementVersion?.Version != current.Version;
        });

        var statusChanges = baseline.Items.Count(item =>
        {
            var current = currentRequirements.SingleOrDefault(x => x.Id == item.RequirementId);
            if (current is null || item.RequirementVersion is null)
            {
                return false;
            }

            using var snapshot = JsonDocument.Parse(item.RequirementVersion.SnapshotJson);
            return snapshot.RootElement.TryGetProperty("status", out var status) &&
                   !string.Equals(status.GetString(), current.Status.ToString(), StringComparison.OrdinalIgnoreCase);
        });

        return new BaselineComparisonResponse(id, added, modified, deleted, statusChanges);
    }

    private static BaselineResponse MapBaseline(Baseline baseline) =>
        new(baseline.Id, baseline.ProjectId, baseline.Name, baseline.Description, baseline.Items.Count, baseline.CreatedAt);
}

public sealed class TestCaseService(IApplicationDbContext db) : ITestCaseService
{
    public async Task<IReadOnlyList<TestCaseResponse>> GetAllAsync(Guid? projectId, CancellationToken cancellationToken)
    {
        var query = db.TestCases.AsNoTracking().Include(x => x.RequirementLinks).AsQueryable();
        if (projectId.HasValue)
        {
            query = query.Where(x => x.ProjectId == projectId);
        }

        var testCases = await query.OrderBy(x => x.TestCaseCode).ToListAsync(cancellationToken);
        return testCases.Select(MapTestCase).ToList();
    }

    public async Task<TestCaseResponse> CreateAsync(CreateTestCaseRequest request, CancellationToken cancellationToken)
    {
        var projectExists = await db.Projects.AnyAsync(x => x.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
        {
            throw new InvalidOperationException("Project was not found.");
        }

        var nextNumber = await NextTestCaseNumberAsync(request.ProjectId, cancellationToken);
        var testCase = new TestCase
        {
            ProjectId = request.ProjectId,
            TestCaseCode = $"TC-{nextNumber:000}",
            Title = request.Title.Trim(),
            Description = request.Description,
            TestType = request.TestType,
            TestMethod = request.TestMethod,
            ExpectedResult = request.ExpectedResult,
            Status = request.Status,
            OwnerId = request.OwnerId,
            CreatedAt = DateTime.UtcNow
        };

        db.TestCases.Add(testCase);
        await db.SaveChangesAsync(cancellationToken);

        var created = await db.TestCases.AsNoTracking().Include(x => x.RequirementLinks).SingleAsync(x => x.Id == testCase.Id, cancellationToken);
        return MapTestCase(created);
    }

    public async Task<TestCaseResponse> LinkRequirementAsync(Guid id, LinkTestCaseRequest request, CancellationToken cancellationToken)
    {
        var testCase = await db.TestCases.Include(x => x.RequirementLinks).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (testCase is null)
        {
            throw new InvalidOperationException("Test case was not found.");
        }

        var requirementExists = await db.Requirements.AnyAsync(x => x.Id == request.RequirementId && !x.IsDeleted, cancellationToken);
        if (!requirementExists)
        {
            throw new InvalidOperationException("Requirement was not found.");
        }

        if (testCase.RequirementLinks.All(x => x.RequirementId != request.RequirementId))
        {
            db.TestCaseRequirementLinks.Add(new TestCaseRequirementLink
            {
                TestCaseId = id,
                RequirementId = request.RequirementId,
                LinkType = string.IsNullOrWhiteSpace(request.LinkType) ? "Verifies" : request.LinkType,
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        var updated = await db.TestCases.AsNoTracking().Include(x => x.RequirementLinks).SingleAsync(x => x.Id == id, cancellationToken);
        return MapTestCase(updated);
    }

    private async Task<int> NextTestCaseNumberAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var codes = await db.TestCases
            .AsNoTracking()
            .Where(x => x.ProjectId == projectId)
            .Select(x => x.TestCaseCode)
            .ToListAsync(cancellationToken);

        var max = codes
            .Select(code => Regex.Match(code, @"\d+$"))
            .Where(match => match.Success)
            .Select(match => int.Parse(match.Value))
            .DefaultIfEmpty(0)
            .Max();

        return max + 1;
    }

    private static TestCaseResponse MapTestCase(TestCase testCase) =>
        new(
            testCase.Id,
            testCase.ProjectId,
            testCase.TestCaseCode,
            testCase.Title,
            testCase.Description,
            testCase.TestType,
            testCase.TestMethod,
            testCase.ExpectedResult,
            testCase.Status,
            testCase.OwnerId,
            testCase.RequirementLinks.Count,
            testCase.CreatedAt);
}
