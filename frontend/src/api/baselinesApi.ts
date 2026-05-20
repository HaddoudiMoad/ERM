import { http, jsonBody } from "@/api/httpClient";
import type { BaselineComparisonResponse, BaselineResponse } from "@/types/api";

export const baselinesApi = {
  list: (projectId?: string) => http<BaselineResponse[]>(`/api/baselines${projectId ? `?projectId=${projectId}` : ""}`),
  create: (payload: { projectId: string; name: string; description?: string | null }) =>
    http<BaselineResponse>("/api/baselines", { method: "POST", body: jsonBody(payload) }),
  compare: (id: string) => http<BaselineComparisonResponse>(`/api/baselines/${id}/compare`),
};
