import { http, jsonBody } from "@/api/httpClient";
import type { TestCaseResponse, TestCaseStatus, TestCaseType } from "@/types/api";

export const testCasesApi = {
  list: (projectId?: string) => http<TestCaseResponse[]>(`/api/test-cases${projectId ? `?projectId=${projectId}` : ""}`),
  create: (payload: {
    projectId: string;
    title: string;
    description?: string | null;
    testType?: TestCaseType | null;
    testMethod?: string | null;
    expectedResult?: string | null;
    status: TestCaseStatus;
    ownerId?: string | null;
  }) => http<TestCaseResponse>("/api/test-cases", { method: "POST", body: jsonBody(payload) }),
  linkRequirement: (id: string, payload: { requirementId: string; linkType: string }) =>
    http<TestCaseResponse>(`/api/test-cases/${id}/requirements`, { method: "POST", body: jsonBody(payload) }),
};
