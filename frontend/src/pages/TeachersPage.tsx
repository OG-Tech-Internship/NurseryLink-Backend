import { useEffect, useState, type FormEvent } from "react";
import { deactivateTeacher, getTeachers } from "../api/teacher";
import { register } from "../api/auth";
import { extractErrorMessage } from "../api/client";
import { Modal } from "../components/Modal";
import type { TeacherDto } from "../types";

export function TeachersPage() {
  const [teachers, setTeachers] = useState<TeacherDto[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [showCreate, setShowCreate] = useState(false);
  const [busyId, setBusyId] = useState<number | null>(null);

  function refresh() {
    setIsLoading(true);
    getTeachers()
      .then(setTeachers)
      .catch((err) => setError(extractErrorMessage(err)))
      .finally(() => setIsLoading(false));
  }

  useEffect(refresh, []);

  async function handleDeactivate(teacherId: number) {
    setBusyId(teacherId);
    setError(null);
    try {
      await deactivateTeacher(teacherId);
      refresh();
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setBusyId(null);
    }
  }

  return (
    <div>
      <div className="page-header">
        <h1>Teachers</h1>
        <button type="button" className="btn" onClick={() => setShowCreate(true)}>
          + New Teacher
        </button>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {isLoading ? (
        <p>Loading...</p>
      ) : teachers.length === 0 ? (
        <div className="empty-state">No teachers found.</div>
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Full name</th>
                <th>Username</th>
                <th>Status</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {teachers.map((teacher) => (
                <tr key={teacher.teacherId}>
                  <td>{teacher.fullName}</td>
                  <td>{teacher.username}</td>
                  <td>
                    <span className={teacher.isActive ? "badge badge--success" : "badge badge--danger"}>
                      {teacher.isActive ? "Active" : "Inactive"}
                    </span>
                  </td>
                  <td>
                    {teacher.isActive && (
                      <button
                        type="button"
                        className="btn btn--danger btn--sm"
                        disabled={busyId === teacher.teacherId}
                        onClick={() => handleDeactivate(teacher.teacherId)}
                      >
                        Deactivate
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showCreate && (
        <CreateTeacherModal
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

function CreateTeacherModal({ onClose, onCreated }: { onClose: () => void; onCreated: () => void }) {
  const [name, setName] = useState("");
  const [userName, setUserName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setIsSubmitting(true);
    try {
      await register({ name, userName, email, password, role: "Teacher" });
      onCreated();
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal title="Create Teacher" onClose={onClose}>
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
