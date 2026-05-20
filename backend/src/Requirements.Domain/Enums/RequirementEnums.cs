namespace Requirements.Domain.Enums;

public enum RequirementType
{
    System,
    Hardware,
    Software,
    Mechanical,
    Electrical,
    Interface,
    Safety,
    Test,
    Performance,
    Functional,
    NonFunctional,
    Regulatory
}

public enum RequirementStatus
{
    Draft,
    InReview,
    Approved,
    Rejected,
    Obsolete,
    Changed,
    Implemented,
    Verified
}

public enum RequirementPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum VerificationMethod
{
    Inspection,
    Analysis,
    Demonstration,
    Test,
    Simulation,
    Review
}

public enum RequirementLinkType
{
    Derives,
    Satisfies,
    Verifies,
    DependsOn,
    ConflictsWith,
    Refines,
    Implements,
    Tests,
    Covers,
    Duplicates
}

public enum RequirementLinkStatus
{
    Proposed,
    Valid,
    Suspect,
    Invalid
}

public enum ReviewStatus
{
    Requested,
    InProgress,
    Approved,
    Rejected,
    NeedsModification,
    Cancelled
}

public enum ReviewDecisionType
{
    Approved,
    Rejected,
    NeedsModification
}

public enum TestCaseStatus
{
    Draft,
    Ready,
    Executed,
    Passed,
    Failed,
    Blocked,
    Obsolete
}

public enum TestCaseType
{
    UnitTest,
    IntegrationTest,
    SystemTest,
    FunctionalTest,
    EnvironmentalTest,
    ElectricalTest,
    SafetyTest
}

public enum ProjectStatus
{
    Planning,
    Active,
    OnHold,
    Completed,
    Archived
}

public enum UserRole
{
    Admin,
    ProjectManager,
    RequirementEngineer,
    Reviewer,
    Tester,
    Viewer
}
