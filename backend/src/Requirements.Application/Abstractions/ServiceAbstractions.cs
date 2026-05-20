using Requirements.Domain.Enums;

namespace Requirements.Application.Abstractions;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
}

public interface IDashboardService
{
    Task<DashboardResponse> GetAsync(CancellationToken cancellationToken);
}

public interface IProjectService
{
    Task<IReadOnlyList<ProjectResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProjectResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ProjectResponse> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken);
    Task<ProjectResponse> UpdateAsync(Guid id, UpdateProjectRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public interface IModuleService
{
    Task<IReadOnlyList<ModuleResponse>> GetAllAsync(Guid? projectId, CancellationToken cancellationToken);
    Task<ModuleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ModuleResponse> CreateAsync(CreateModuleRequest request, CancellationToken cancellationToken);
    Task<ModuleResponse> UpdateAsync(Guid id, UpdateModuleRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public interface IRequirementService
{
    Task<IReadOnlyList<RequirementResponse>> GetAllAsync(Guid? moduleId, string? search, CancellationToken cancellationToken);
    Task<RequirementResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<RequirementTreeNode>> GetTreeAsync(Guid moduleId, CancellationToken cancellationToken);
    Task<RequirementResponse> CreateAsync(CreateRequirementRequest request, CancellationToken cancellationToken);
    Task<RequirementResponse> UpdateAsync(Guid id, UpdateRequirementRequest request, CancellationToken cancellationToken);
    Task<RequirementResponse> ApproveAsync(Guid id, string? comment, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<RequirementHistoryItem>> GetHistoryAsync(Guid id, CancellationToken cancellationToken);
}

public interface ITraceabilityService
{
    Task<IReadOnlyList<RequirementLinkResponse>> GetLinksAsync(Guid? requirementId, CancellationToken cancellationToken);
    Task<RequirementLinkResponse> CreateLinkAsync(CreateRequirementLinkRequest request, CancellationToken cancellationToken);
    Task DeleteLinkAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<TraceabilityMatrixRow>> GetMatrixAsync(Guid? projectId, RequirementLinkType? linkType, RequirementLinkStatus? status, CancellationToken cancellationToken);
    Task<ImpactAnalysisResponse> GetImpactAsync(Guid requirementId, CancellationToken cancellationToken);
}

public interface IReviewService
{
    Task<IReadOnlyList<ReviewResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ReviewResponse> CreateAsync(CreateReviewRequest request, CancellationToken cancellationToken);
    Task<ReviewResponse> DecideAsync(Guid id, CreateReviewDecisionRequest request, CancellationToken cancellationToken);
}

public interface IBaselineService
{
    Task<IReadOnlyList<BaselineResponse>> GetAllAsync(Guid? projectId, CancellationToken cancellationToken);
    Task<BaselineResponse> CreateAsync(CreateBaselineRequest request, CancellationToken cancellationToken);
    Task<BaselineComparisonResponse> CompareAsync(Guid id, CancellationToken cancellationToken);
}

public interface ITestCaseService
{
    Task<IReadOnlyList<TestCaseResponse>> GetAllAsync(Guid? projectId, CancellationToken cancellationToken);
    Task<TestCaseResponse> CreateAsync(CreateTestCaseRequest request, CancellationToken cancellationToken);
    Task<TestCaseResponse> LinkRequirementAsync(Guid id, LinkTestCaseRequest request, CancellationToken cancellationToken);
}
