import type { RequirementPriority, RequirementStatus, RequirementType, VerificationMethod } from "@/types/api";

export const requirementTypes: RequirementType[] = [
  "System",
  "Hardware",
  "Software",
  "Mechanical",
  "Electrical",
  "Interface",
  "Safety",
  "Test",
  "Performance",
  "Functional",
  "NonFunctional",
  "Regulatory",
];

export const requirementPriorities: RequirementPriority[] = ["Low", "Medium", "High", "Critical"];

export const requirementStatuses: RequirementStatus[] = [
  "Draft",
  "InReview",
  "Approved",
  "Rejected",
  "Obsolete",
  "Changed",
  "Implemented",
  "Verified",
];

export const verificationMethods: VerificationMethod[] = [
  "Inspection",
  "Analysis",
  "Demonstration",
  "Test",
  "Simulation",
  "Review",
];
