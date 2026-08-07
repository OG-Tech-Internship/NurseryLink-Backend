import type { ReactNode } from "react";
import { BrowserRouter, Route, Routes } from "react-router-dom";
import { AuthProvider } from "./auth/AuthContext";
import { ProtectedRoute } from "./auth/ProtectedRoute";
import { Layout } from "./components/Layout";
import { LoginPage } from "./pages/LoginPage";
import { DashboardPage } from "./pages/DashboardPage";
import { AdminsPage } from "./pages/AdminsPage";
import { TeachersPage } from "./pages/TeachersPage";
import { StudentsPage } from "./pages/StudentsPage";
import { ClassesPage } from "./pages/ClassesPage";
import { PrivilegeNames } from "./types";

function withLayout(children: ReactNode) {
  return <Layout>{children}</Layout>;
}

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          <Route
            path="/"
            element={
              <ProtectedRoute requiredPrivilege={PrivilegeNames.ViewReports}>
                {withLayout(<DashboardPage />)}
              </ProtectedRoute>
            }
          />

          <Route
            path="/admins"
            element={
              <ProtectedRoute requiredPrivilege={PrivilegeNames.ManageAdmins}>
                {withLayout(<AdminsPage />)}
              </ProtectedRoute>
            }
          />

          <Route
            path="/teachers"
            element={
              <ProtectedRoute requiredPrivilege={PrivilegeNames.ManageTeachers}>
                {withLayout(<TeachersPage />)}
              </ProtectedRoute>
            }
          />

          <Route
            path="/students"
            element={
              <ProtectedRoute requiredPrivilege={PrivilegeNames.ManageStudents}>
                {withLayout(<StudentsPage />)}
              </ProtectedRoute>
            }
          />

          <Route
            path="/classes"
            element={
              <ProtectedRoute requiredPrivilege={PrivilegeNames.ManageStudents}>
                {withLayout(<ClassesPage />)}
              </ProtectedRoute>
            }
          />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}
