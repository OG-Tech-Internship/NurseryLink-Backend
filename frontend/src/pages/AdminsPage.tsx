import { useEffect, useState, type FormEvent } from "react";
import { createAdmin, getAdmins, getPrivileges } from "../api/admin";
import { extractErrorMessage } from "../api/client";
import { Modal } from "../components/Modal";
import { useAuth } from "../auth/AuthContext";
import type { AdminDto } from "../types";

export function AdminsPage() {
  const { hasPrivilege } = useAuth();
  const [admins, setAdmins] = useState<AdminDto[]>([]);
  const [privileges, setPrivileges] = useState<string[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [showCreate, setShowCreate] = useState(false);

  function refresh() {
    setIsLoading(true);
    Promise.all([getAdmins(), getPrivileges()])
      .then(([adminsData, privilegesData]) => {
        setAdmins(adminsData);
        setPrivileges(privilegesData);
      })
      .catch((err) => setError(extractErrorMessage(err)))
      .finally(() => setIsLoading(false));
  }

  useEffect(refresh, []);

  return (
    <div>
      <div className="page-header">
        <h1>Admins</h1>
        <button type="button" className="btn" onClick={() => setShowCreate(true)}>
          + New Admin
        </button>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {isLoading ? (
        <p>Loading...</p>
      ) : admins.length === 0 ? (
        <div className="empty-state">No admins found.</div>
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Username</th>
                <th>Email</th>
                <th>Status</th>
                <th>Created by</th>
                <th>Privileges</th>
              </tr>
            </thead>
            <tbody>
              {admins.map((admin) => (
                <tr key={admin.adminId}>
                  <td>{admin.name}</td>
                  <td>{admin.userName}</td>
                  <td>{admin.email}</td>
                  <td>
                    <span className={admin.isActive ? "badge badge--success" : "badge badge--danger"}>
                      {admin.isActive ? "Active" : "Inactive"}
                    </span>
                  </td>
                  <td>{admin.createdByAdminName ?? "—"}</td>
                  <td>
                    <div className="privilege-tags">
                      {admin.privileges.length === 0 ? (
                        <span className="badge">None</span>
                      ) : (
                        admin.privileges.map((p) => (
                          <span key={p} className="badge">
                            {p}
                          </span>
                        ))
                      )}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showCreate && (
        <CreateAdminModal
          catalogPrivileges={privileges}
          ownedPrivileges={privileges.filter(hasPrivilege)}
          onClose={() => setShowCreate(false)}
          onCreated={() => {
            setShowCreate(false);
            refresh();
          }}
        />
      )}
    </div>
  );
}

function CreateAdminModal({
  catalogPrivileges,
  ownedPrivileges,
  onClose,
  onCreated,
}: {
  catalogPrivileges: string[];
  ownedPrivileges: string[];
  onClose: () => void;
  onCreated: () => void;
}) {
  const [name, setName] = useState("");
  const [userName, setUserName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [selected, setSelected] = useState<string[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  function toggle(privilege: string) {
    setSelected((prev) =>
      prev.includes(privilege) ? prev.filter((p) => p !== privilege) : [...prev, privilege]
    );
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setIsSubmitting(true);
    try {
      await createAdmin({ name, userName, email, password, privileges: selected });
      onCreated();
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal title="Create Admin" onClose={onClose}>
      <form onSubmit={handleSubmit}>
        {error && <div className="alert alert--error">{error}</div>}

        <div className="form-field">
          <label htmlFor="name">Full name</label>
          <input id="name" value={name} onChange={(e) => setName(e.target.value)} required />
        </div>
        <div className="form-field">
          <label htmlFor="userName">Username</label>
          <input id="userName" value={userName} onChange={(e) => setUserName(e.target.value)} required />
        </div>
        <div className="form-field">
          <label htmlFor="email">Email</label>
          <input
            id="email"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        </div>
        <div className="form-field">
          <label htmlFor="password">Password</label>
          <input
            id="password"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            minLength={8}
            required
          />
        </div>

        <div className="form-field">
          <label>Privileges</label>
          <div className="checkbox-grid">
            {catalogPrivileges.map((privilege) => {
              const owned = ownedPrivileges.includes(privilege);
              return (
                <label key={privilege} className="checkbox-item">
                  <input
                    type="checkbox"
                    checked={selected.includes(privilege)}
                    disabled={!owned}
                    onChange={() => toggle(privilege)}
                  />
                  {privilege}
                  {!owned && " (not held)"}
                </label>
              );
            })}
          </div>
        </div>

        <div className="modal__actions">
          <button type="button" className="btn btn--secondary" onClick={onClose}>
            Cancel
          </button>
          <button type="submit" className="btn" disabled={isSubmitting}>
            {isSubmitting ? "Creating..." : "Create"}
          </button>
        </div>
      </form>
    </Modal>
  );
}
