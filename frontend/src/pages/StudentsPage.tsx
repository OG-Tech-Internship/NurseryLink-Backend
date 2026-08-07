import { useEffect, useState, type FormEvent } from "react";
import { createStudent, getStudents, transferStudent, updateStudent } from "../api/student";
import { getClasses } from "../api/class";
import { extractErrorMessage } from "../api/client";
import { Modal } from "../components/Modal";
import type { ClassDto, StudentDto } from "../types";

export function StudentsPage() {
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [classes, setClasses] = useState<ClassDto[]>([]);
  const [classFilter, setClassFilter] = useState<string>("");
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [showCreate, setShowCreate] = useState(false);
  const [editingStudent, setEditingStudent] = useState<StudentDto | null>(null);
  const [transferringStudent, setTransferringStudent] = useState<StudentDto | null>(null);

  function refresh() {
    setIsLoading(true);
    const classId = classFilter ? Number(classFilter) : undefined;
    Promise.all([getStudents(classId), classes.length ? Promise.resolve(classes) : getClasses()])
      .then(([studentsData, classesData]) => {
        setStudents(studentsData);
        setClasses(classesData);
      })
      .catch((err) => setError(extractErrorMessage(err)))
      .finally(() => setIsLoading(false));
  }

  useEffect(refresh, [classFilter]);

  return (
    <div>
      <div className="page-header">
        <h1>Students</h1>
        <button type="button" className="btn" onClick={() => setShowCreate(true)}>
          + New Student
        </button>
      </div>

      <div className="toolbar">
        <div className="form-field" style={{ marginBottom: 0, minWidth: 220 }}>
          <label htmlFor="classFilter">Filter by class</label>
          <select id="classFilter" value={classFilter} onChange={(e) => setClassFilter(e.target.value)}>
            <option value="">All classes</option>
            {classes.map((cls) => (
              <option key={cls.classId} value={cls.classId}>
                {cls.className}
              </option>
            ))}
          </select>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {isLoading ? (
        <p>Loading...</p>
      ) : students.length === 0 ? (
        <div className="empty-state">No students found.</div>
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Full name</th>
                <th>Student code</th>
                <th>Date of birth</th>
                <th>Class</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {students.map((student) => (
                <tr key={student.studentId}>
                  <td>{student.fullName}</td>
                  <td>{student.studentCode}</td>
                  <td>{new Date(student.dateOfBirth).toLocaleDateString()}</td>
                  <td>{student.className}</td>
                  <td style={{ display: "flex", gap: "0.4rem" }}>
                    <button
                      type="button"
                      className="btn btn--secondary btn--sm"
                      onClick={() => setEditingStudent(student)}
                    >
                      Edit
                    </button>
                    <button
                      type="button"
                      className="btn btn--secondary btn--sm"
                      onClick={() => setTransferringStudent(student)}
                    >
                      Transfer
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showCreate && (
        <CreateStudentModal
          classes={classes}
          onClose={() => setShowCreate(false)}
          onSaved={() => {
            setShowCreate(false);
            refresh();
          }}
        />
      )}

      {editingStudent && (
        <EditStudentModal
          student={editingStudent}
          onClose={() => setEditingStudent(null)}
          onSaved={() => {
            setEditingStudent(null);
            refresh();
          }}
        />
      )}

      {transferringStudent && (
        <TransferStudentModal
          student={transferringStudent}
          classes={classes}
          onClose={() => setTransferringStudent(null)}
          onSaved={() => {
            setTransferringStudent(null);
            refresh();
          }}
        />
      )}
    </div>
  );
}

function CreateStudentModal({
  classes,
  onClose,
  onSaved,
}: {
  classes: ClassDto[];
  onClose: () => void;
  onSaved: () => void;
}) {
  const [fullName, setFullName] = useState("");
  const [studentCode, setStudentCode] = useState("");
  const [dateOfBirth, setDateOfBirth] = useState("");
  const [classId, setClassId] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setIsSubmitting(true);
    try {
      await createStudent({ fullName, studentCode, dateOfBirth, classId: Number(classId) });
      onSaved();
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal title="Create Student" onClose={onClose}>
      <form onSubmit={handleSubmit}>
        {error && <div className="alert alert--error">{error}</div>}

        <div className="form-field">
          <label htmlFor="fullName">Full name</label>
          <input id="fullName" value={fullName} onChange={(e) => setFullName(e.target.value)} required />
        </div>
        <div className="form-field">
          <label htmlFor="studentCode">Student code</label>
          <input
            id="studentCode"
            value={studentCode}
            onChange={(e) => setStudentCode(e.target.value)}
            required
          />
        </div>
        <div className="form-field">
          <label htmlFor="dateOfBirth">Date of birth</label>
          <input
            id="dateOfBirth"
            type="date"
            value={dateOfBirth}
            onChange={(e) => setDateOfBirth(e.target.value)}
            required
          />
        </div>
        <div className="form-field">
          <label htmlFor="classId">Class</label>
          <select id="classId" value={classId} onChange={(e) => setClassId(e.target.value)} required>
            <option value="" disabled>
              Select a class
            </option>
            {classes.map((cls) => (
              <option key={cls.classId} value={cls.classId}>
                {cls.className}
              </option>
            ))}
          </select>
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

function EditStudentModal({
  student,
  onClose,
  onSaved,
}: {
  student: StudentDto;
  onClose: () => void;
  onSaved: () => void;
}) {
  const [fullName, setFullName] = useState(student.fullName);
  const [dateOfBirth, setDateOfBirth] = useState(student.dateOfBirth.slice(0, 10));
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setIsSubmitting(true);
    try {
      await updateStudent(student.studentId, { fullName, dateOfBirth });
      onSaved();
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal title="Edit Student" onClose={onClose}>
      <form onSubmit={handleSubmit}>
        {error && <div className="alert alert--error">{error}</div>}

        <div className="form-field">
          <label htmlFor="editFullName">Full name</label>
          <input
            id="editFullName"
            value={fullName}
            onChange={(e) => setFullName(e.target.value)}
            required
          />
        </div>
        <div className="form-field">
          <label htmlFor="editDateOfBirth">Date of birth</label>
          <input
            id="editDateOfBirth"
            type="date"
            value={dateOfBirth}
            onChange={(e) => setDateOfBirth(e.target.value)}
            required
          />
        </div>

        <div className="modal__actions">
          <button type="button" className="btn btn--secondary" onClick={onClose}>
            Cancel
          </button>
          <button type="submit" className="btn" disabled={isSubmitting}>
            {isSubmitting ? "Saving..." : "Save"}
          </button>
        </div>
      </form>
    </Modal>
  );
}

function TransferStudentModal({
  student,
  classes,
  onClose,
  onSaved,
}: {
  student: StudentDto;
  classes: ClassDto[];
  onClose: () => void;
  onSaved: () => void;
}) {
  const [classId, setClassId] = useState(String(student.classId));
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setIsSubmitting(true);
    try {
      await transferStudent(student.studentId, { classId: Number(classId) });
      onSaved();
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal title={`Transfer ${student.fullName}`} onClose={onClose}>
      <form onSubmit={handleSubmit}>
        {error && <div className="alert alert--error">{error}</div>}

        <div className="form-field">
          <label htmlFor="transferClassId">New class</label>
          <select
            id="transferClassId"
            value={classId}
            onChange={(e) => setClassId(e.target.value)}
            required
          >
            {classes.map((cls) => (
              <option key={cls.classId} value={cls.classId}>
                {cls.className}
              </option>
            ))}
          </select>
        </div>

        <div className="modal__actions">
          <button type="button" className="btn btn--secondary" onClick={onClose}>
            Cancel
          </button>
          <button type="submit" className="btn" disabled={isSubmitting}>
            {isSubmitting ? "Transferring..." : "Transfer"}
          </button>
        </div>
      </form>
    </Modal>
  );
}
