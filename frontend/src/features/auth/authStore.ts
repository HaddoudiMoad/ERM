import { create } from "zustand";
import type { UserResponse } from "@/types/api";

interface AuthState {
  token: string | null;
  user: UserResponse | null;
  setSession: (token: string, user: UserResponse) => void;
  logout: () => void;
}

const initialToken = localStorage.getItem("erm.token");
const initialUser = localStorage.getItem("erm.user");

export const useAuthStore = create<AuthState>((set) => ({
  token: initialToken,
  user: initialUser ? (JSON.parse(initialUser) as UserResponse) : null,
  setSession: (token, user) => {
    localStorage.setItem("erm.token", token);
    localStorage.setItem("erm.user", JSON.stringify(user));
    set({ token, user });
  },
  logout: () => {
    localStorage.removeItem("erm.token");
    localStorage.removeItem("erm.user");
    set({ token: null, user: null });
  },
}));
