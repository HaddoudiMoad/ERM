import { http, jsonBody } from "@/api/httpClient";
import type { ProjectResponse, ProjectStatus } from "@/types/api";

export interface ProjectPayload {
  code: string;
  name: string;
  description?: string | null;
  customer?: string | null;
  status: ProjectStatus;
  ownerId?: string | null;
}

export const projectsApi = {
  list: () => http<ProjectResponse[]>("/api/projects"),
  detail: (id: string) => http<ProjectResponse>(`/api/projects/${id}`),
  create: (payload: ProjectPayload) =>
    http<ProjectResponse>("/api/projects", { method: "POST", body: jsonBody(payload) }),
  update: (id: string, payload: ProjectPayload) =>
    http<ProjectResponse>(`/api/projects/${id}`, { method: "PUT", body: jsonBody(payload) }),
  remove: (id: string) => http<void>(`/api/projects/${id}`, { method: "DELETE" }),
};
