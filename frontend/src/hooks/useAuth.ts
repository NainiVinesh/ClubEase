"use client";

import { useRouter } from "next/navigation";
import { useAuthStore } from "@/store/auth";
import { authService } from "@/services/auth.service";
import { dashboardPath } from "@/utils/status";

/** Convenience hook exposing the current auth state and login/logout actions. */
export function useAuth() {
  const router = useRouter();
  const { user, accessToken, refreshToken, hydrated, setAuth, clear } = useAuthStore();

  async function login(email: string, password: string) {
    const auth = await authService.login(email, password);
    setAuth(auth);
    router.push(dashboardPath(auth.user.role));
    return auth;
  }

  async function logout() {
    try {
      if (refreshToken) await authService.logout(refreshToken);
    } finally {
      clear();
      router.push("/login");
    }
  }

  return {
    user,
    isAuthenticated: Boolean(accessToken && user),
    hydrated,
    login,
    logout,
  };
}
