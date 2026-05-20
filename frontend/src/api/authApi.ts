import { http, jsonBody } from "@/api/httpClient";
import type { AuthResponse, UserRole } from "@/types/api";

export interface LoginPayload {
  email: string;
  password: string;
}

export interface RegisterPayload extends LoginPayload {
  fullName: string;
  role: UserRole;
}

export const authApi = {
  login: (payload: LoginPayload) =>
    http<AuthResponse>("/api/auth/login", {
      method: "POST",
      body: jsonBody(payload),
    }),
  register: (payload: RegisterPayload) =>
    http<AuthResponse>("/api/auth/register", {
      method: "POST",
      body: jsonBody(payload),
    }),
};
