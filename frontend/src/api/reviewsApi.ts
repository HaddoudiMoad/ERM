import { http, jsonBody } from "@/api/httpClient";
import type { ReviewDecisionType, ReviewResponse } from "@/types/api";

export const reviewsApi = {
  list: () => http<ReviewResponse[]>("/api/reviews"),
  create: (payload: { requirementId: string; reviewerId: string }) =>
    http<ReviewResponse>("/api/reviews", { method: "POST", body: jsonBody(payload) }),
  decide: (id: string, payload: { decision: ReviewDecisionType; comment?: string | null }) =>
    http<ReviewResponse>(`/api/reviews/${id}/decision`, { method: "POST", body: jsonBody(payload) }),
};
