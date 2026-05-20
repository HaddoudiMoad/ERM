import { http, jsonBody } from "@/api/httpClient";
import type { RequirementLinkResponse, RequirementLinkStatus, RequirementLinkType } from "@/types/api";

export interface LinkPayload {
  sourceRequirementId: string;
  targetRequirementId: string;
  linkType: RequirementLinkType;
  status: RequirementLinkStatus;
}

export const linksApi = {
  list: (requirementId?: string) =>
    http<RequirementLinkResponse[]>(`/api/links${requirementId ? `?requirementId=${requirementId}` : ""}`),
  create: (payload: LinkPayload) =>
    http<RequirementLinkResponse>("/api/links", { method: "POST", body: jsonBody(payload) }),
  remove: (id: string) => http<void>(`/api/links/${id}`, { method: "DELETE" }),
};
