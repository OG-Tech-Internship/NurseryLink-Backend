import type { ReactNode } from "react";
import { Navigate } from "react-router-dom";
import { useAuth } from "./AuthContext";

interface ProtectedRouteProps {
  children: ReactNode;
  requiredPrivilege?: string;
}

export function ProtectedRoute({ children, requiredPrivilege }: ProtectedRouteProps) {
  const { isAuthenticated, hasPrivilege } = useAuth();

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (requiredPrivilege && !hasPrivilege(requiredPrivilege)) {
    return <Navigate to="/" replace />;
  }

  return <>{children}</>;
}
