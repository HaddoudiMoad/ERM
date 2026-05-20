import { http, jsonBody } from "@/api/httpClient";
import type { ModuleResponse, ProjectStatus } from "@/types/api";

export interface ModulePayload {
  projectId: string;
  name: string;
  prefix: string;
  description?: string | null;
  numberingFormat?: string | null;
  status: ProjectStatus;
  ownerId?: string | null;
}

export const modulesApi = {
  list: (projectId?: string) => http<ModuleResponse[]>(`/api/modules${projectId ? `?projectId=${projectId}` : ""}`),
  detail: (id: string) => http<ModuleResponse>(`/api/modules/${id}`),
  create: (payload: ModulePayload) =>
    http<ModuleResponse>("/api/modules", { method: "POST", body: jsonBody(payload) }),
  update: (id: string, payload: Omit<ModulePayload, "projectId">) =>
    http<ModuleResponse>(`/api/modules/${id}`, { method: "PUT", body: jsonBody(payload) }),
  remove: (id: string) => http<void>(`/api/modules/${id}`, { method: "DELETE" }),
};
