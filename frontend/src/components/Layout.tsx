import type { ReactNode } from "react";
import { NavLink } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";
import { PrivilegeNames } from "../types";

interface NavItem {
  to: string;
  label: string;
  privilege?: string;
}

const NAV_ITEMS: NavItem[] = [
  { to: "/", label: "Dashboard", privilege: PrivilegeNames.ViewReports },
  { to: "/admins", label: "Admins", privilege: PrivilegeNames.ManageAdmins },
  { to: "/teachers", label: "Teachers", privilege: PrivilegeNames.ManageTeachers },
  { to: "/students", label: "Students", privilege: PrivilegeNames.ManageStudents },
  { to: "/classes", label: "Classes", privilege: PrivilegeNames.ManageStudents },
];

export function Layout({ children }: { children: ReactNode }) {
  const { claims, hasPrivilege, logout } = useAuth();
  const visibleItems = NAV_ITEMS.filter((item) => !item.privilege || hasPrivilege(item.privilege));

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="sidebar__brand">NurseryLink</div>
        <nav className="sidebar__nav">
          {visibleItems.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.to === "/"}
              className={({ isActive }) =>
                isActive ? "sidebar__link sidebar__link--active" : "sidebar__link"
              }
            >
              {item.label}
            </NavLink>
          ))}
        </nav>
      </aside>
      <div className="main">
        <header className="topbar">
          <div />
          <div className="topbar__user">
            <span>{claims?.name || claims?.userName}</span>
            <button type="button" className="btn btn--secondary btn--sm" onClick={logout}>
              Log out
            </button>
          </div>
        </header>
        <main className="content">{children}</main>
      </div>
    </div>
  );
}
