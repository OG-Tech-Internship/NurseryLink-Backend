import { createContext, use, useCallback, useMemo, useState, type ReactNode } from "react";
import { TOKEN_STORAGE_KEY } from "../api/client";
import { login as loginRequest } from "../api/auth";
import { decodeToken, isTokenExpired, type AuthClaims } from "./jwt";
import type { LoginDto } from "../types";

interface AuthContextValue {
  claims: AuthClaims | null;
  isAuthenticated: boolean;
  login: (dto: LoginDto) => Promise<void>;
  logout: () => void;
  hasPrivilege: (privilege: string) => boolean;
}

const AuthContext = createContext<AuthContextValue | null>(null);

function loadInitialClaims(): AuthClaims | null {
  const token = localStorage.getItem(TOKEN_STORAGE_KEY);
  if (!token) return null;

  try {
    const claims = decodeToken(token);
    if (isTokenExpired(claims)) {
      localStorage.removeItem(TOKEN_STORAGE_KEY);
      return null;
    }
    return claims;
  } catch {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [claims, setClaims] = useState<AuthClaims | null>(loadInitialClaims);

  const login = useCallback(async (dto: LoginDto) => {
    const response = await loginRequest(dto);
    if (!response.token) {
      throw new Error(response.message || "Login failed");
    }
    localStorage.setItem(TOKEN_STORAGE_KEY, response.token);
    setClaims(decodeToken(response.token));
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    setClaims(null);
  }, []);

  const hasPrivilege = useCallback(
    (privilege: string) => claims?.privileges.includes(privilege) ?? false,
    [claims]
  );

  const value = useMemo<AuthContextValue>(
    () => ({ claims, isAuthenticated: claims !== null, login, logout, hasPrivilege }),
    [claims, login, logout, hasPrivilege]
  );

  return <AuthContext value={value}>{children}</AuthContext>;
}

export function useAuth(): AuthContextValue {
  const context = use(AuthContext);
  if (!context) throw new Error("useAuth must be used within an AuthProvider");
  return context;
}
