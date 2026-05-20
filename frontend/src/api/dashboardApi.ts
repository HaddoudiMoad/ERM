import { http } from "@/api/httpClient";
import type { DashboardResponse } from "@/types/api";

export const dashboardApi = {
  get: () => http<DashboardResponse>("/api/dashboard"),
};
