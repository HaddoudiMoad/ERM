import { http } from "@/api/httpClient";
import type { UserResponse } from "@/types/api";

export const usersApi = {
  list: () => http<UserResponse[]>("/api/users"),
};
