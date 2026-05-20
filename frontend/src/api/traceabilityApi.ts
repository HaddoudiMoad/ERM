import { http } from "@/api/httpClient";
import type { ImpactAnalysisResponse, RequirementLinkStatus, RequirementLinkType, TraceabilityMatrixRow } from "@/types/api";

export const traceabilityApi = {
  matrix: (params?: { projectId?: string; linkType?: RequirementLinkType; status?: RequirementLinkStatus }) => {
    const search = new URLSearchParams();
    if (params?.projectId) search.set("projectId", params.projectId);
    if (params?.linkType) search.set("linkType", params.linkType);
    if (params?.status) search.set("status", params.status);
    const query = search.toString();
    return http<TraceabilityMatrixRow[]>(`/api/traceability/matrix${query ? `?${query}` : ""}`);
  },
  impact: (requirementId: string) => http<ImpactAnalysisResponse>(`/api/traceability/impact/${requirementId}`),
};
