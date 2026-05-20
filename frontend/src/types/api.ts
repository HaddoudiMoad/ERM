export type UserRole =
  | "Admin"
  | "ProjectManager"
  | "RequirementEngineer"
  | "Reviewer"
  | "Tester"
  | "Viewer";

export type ProjectStatus = "Planning" | "Active" | "OnHold" | "Completed" | "Archived";

export type RequirementType =
  | "System"
  | "Hardware"
  | "Software"
  | "Mechanical"
  | "Electrical"
  | "Interface"
  | "Safety"
  | "Test"
  | "Performance"
  | "Functional"
  | "NonFunctional"
  | "Regulatory";

export type RequirementStatus =
  | "Draft"
  | "InReview"
  | "Approved"
  | "Rejected"
  | "Obsolete"
  | "Changed"
  | "Implemented"
  | "Verified";

export type RequirementPriority = "Low" | "Medium" | "High" | "Critical";
export type VerificationMethod = "Inspection" | "Analysis" | "Demonstration" | "Test" | "Simulation" | "Review";
export type RequirementLinkType =
  | "Derives"
  | "Satisfies"
  | "Verifies"
  | "DependsOn"
  | "ConflictsWith"
  | "Refines"
  | "Implements"
  | "Tests"
  | "Covers"
  | "Duplicates";
export type RequirementLinkStatus = "Proposed" | "Valid" | "Suspect" | "Invalid";
export type ReviewStatus = "Requested" | "InProgress" | "Approved" | "Rejected" | "NeedsModification" | "Cancelled";
export type ReviewDecisionType = "Approved" | "Rejected" | "NeedsModification";
export type TestCaseStatus = "Draft" | "Ready" | "Executed" | "Passed" | "Failed" | "Blocked" | "Obsolete";
export type TestCaseType =
  | "UnitTest"
  | "IntegrationTest"
  | "SystemTest"
  | "FunctionalTest"
  | "EnvironmentalTest"
  | "ElectricalTest"
  | "SafetyTest";

export interface UserResponse {
  id: string;
  fullName: string;
  email: string;
  role: UserRole;
}

export interface AuthResponse {
  token: string;
  user: UserResponse;
}

export interface DashboardBucket {
  name: string;
  value: number;
}

export interface DashboardResponse {
  totalProjects: number;
  totalRequirements: number;
  approvedRequirements: number;
  requirementsInReview: number;
  orphanRequirements: number;
  unverifiedRequirements: number;
  traceabilityCoverage: number;
  verificationCoverage: number;
  requirementsByStatus: DashboardBucket[];
  requirementsByType: DashboardBucket[];
  requirementsByPriority: DashboardBucket[];
  recentChanges: RequirementHistoryItem[];
}

export interface ProjectResponse {
  id: string;
  code: string;
  name: string;
  description?: string | null;
  customer?: string | null;
  status: ProjectStatus;
  ownerId?: string | null;
  ownerName?: string | null;
  moduleCount: number;
  requirementCount: number;
  createdAt: string;
  updatedAt?: string | null;
}

export interface ModuleResponse {
  id: string;
  projectId: string;
  name: string;
  prefix: string;
  description?: string | null;
  numberingFormat: string;
  status: ProjectStatus;
  ownerId?: string | null;
  ownerName?: string | null;
  requirementCount: number;
  createdAt: string;
}

export interface RequirementResponse {
  id: string;
  moduleId: string;
  parentId?: string | null;
  requirementCode: string;
  title: string;
  description: string;
  type: RequirementType;
  status: RequirementStatus;
  priority: RequirementPriority;
  criticality?: string | null;
  verificationMethod?: VerificationMethod | null;
  rationale?: string | null;
  source?: string | null;
  ownerId?: string | null;
  ownerName?: string | null;
  authorId?: string | null;
  authorName?: string | null;
  version: number;
  orderIndex: number;
  createdAt: string;
  updatedAt?: string | null;
  linkCount: number;
  testCaseCount: number;
}

export interface RequirementTreeNode {
  id: string;
  moduleId: string;
  parentId?: string | null;
  requirementCode: string;
  title: string;
  type: RequirementType;
  status: RequirementStatus;
  priority: RequirementPriority;
  orderIndex: number;
  children: RequirementTreeNode[];
}

export interface RequirementHistoryItem {
  id: string;
  requirementId: string;
  requirementCode: string;
  version: number;
  changeReason?: string | null;
  changedByName?: string | null;
  changedAt: string;
}

export interface RequirementLinkResponse {
  id: string;
  sourceRequirementId: string;
  sourceRequirementCode: string;
  sourceTitle: string;
  targetRequirementId: string;
  targetRequirementCode: string;
  targetTitle: string;
  linkType: RequirementLinkType;
  status: RequirementLinkStatus;
  createdAt: string;
}

export interface TraceabilityMatrixRow {
  linkId: string;
  source: string;
  sourceType: RequirementType;
  sourceStatus: RequirementStatus;
  linkType: RequirementLinkType;
  target: string;
  targetType: RequirementType;
  targetStatus: RequirementStatus;
  status: RequirementLinkStatus;
}

export interface ImpactNode {
  requirementId: string;
  requirementCode: string;
  title: string;
  status: RequirementStatus;
  depth: number;
}

export interface ImpactAnalysisResponse {
  changedRequirementId: string;
  changedRequirementCode: string;
  impacted: ImpactNode[];
}

export interface ReviewResponse {
  id: string;
  requirementId: string;
  requirementCode: string;
  reviewerId: string;
  reviewerName: string;
  status: ReviewStatus;
  createdAt: string;
  completedAt?: string | null;
}

export interface BaselineResponse {
  id: string;
  projectId: string;
  name: string;
  description?: string | null;
  itemCount: number;
  createdAt: string;
}

export interface BaselineComparisonResponse {
  baselineId: string;
  added: number;
  modified: number;
  deleted: number;
  statusChanges: number;
}

export interface TestCaseResponse {
  id: string;
  projectId: string;
  testCaseCode: string;
  title: string;
  description?: string | null;
  testType?: TestCaseType | null;
  testMethod?: string | null;
  expectedResult?: string | null;
  status: TestCaseStatus;
  ownerId?: string | null;
  linkedRequirementCount: number;
  createdAt: string;
}
