import { http, jsonBody } from "@/api/httpClient";
import type {
  RequirementHistoryItem,
  RequirementPriority,
  RequirementResponse,
  RequirementStatus,
  RequirementTreeNode,
  RequirementType,
  VerificationMethod,
} from "@/types/api";

export interface RequirementPayload {
  moduleId?: string;
  parentId?: string | null;
  title: string;
  description: string;
  type: RequirementType;
  status?: RequirementStatus;
  priority: RequirementPriority;
  criticality?: string | null;
  verificationMethod?: VerificationMethod | null;
  rationale?: string | null;
  source?: string | null;
  ownerId?: string | null;
  orderIndex?: number;
  changeReason?: string | null;
}

export const requirementsApi = {
  list: (params?: { moduleId?: string; search?: string }) => {
    const searchParams = new URLSearchParams();
    if (params?.moduleId) searchParams.set("moduleId", params.moduleId);
    if (params?.search) searchParams.set("search", params.search);
    const query = searchParams.toString();
    return http<RequirementResponse[]>(`/api/requirements${query ? `?${query}` : ""}`);
  },
  detail: (id: string) => http<RequirementResponse>(`/api/requirements/${id}`),
  tree: (moduleId: string) => http<RequirementTreeNode[]>(`/api/requirements/tree/${moduleId}`),
  history: (id: string) => http<RequirementHistoryItem[]>(`/api/requirements/${id}/history`),
  create: (payload: RequirementPayload & { moduleId: string }) =>
    http<RequirementResponse>("/api/requirements", { method: "POST", body: jsonBody(payload) }),
  update: (id: string, payload: RequirementPayload) =>
    http<RequirementResponse>(`/api/requirements/${id}`, { method: "PUT", body: jsonBody(payload) }),
  approve: (id: string, comment?: string) =>
    http<RequirementResponse>(`/api/requirements/${id}/approve`, {
      method: "POST",
      body: jsonBody({ comment }),
    }),
  remove: (id: string) => http<void>(`/api/requirements/${id}`, { method: "DELETE" }),
};
