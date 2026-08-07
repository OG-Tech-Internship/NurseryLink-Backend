import { useEffect, useState, type FormEvent } from "react";
import { createClass, getClasses, updateClass } from "../api/class";
import { getTeachers } from "../api/teacher";
import { extractErrorMessage } from "../api/client";
import { Modal } from "../components/Modal";
import type { ClassDto, TeacherDto } from "../types";

export function ClassesPage() {
  const [classes, setClasses] = useState<ClassDto[]>([]);
  const [teachers, setTeachers] = useState<TeacherDto[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [editingClass, setEditingClass] = useState<ClassDto | "new" | null>(null);

  function refresh() {
    setIsLoading(true);
    Promise.all([getClasses(), getTeachers()])
      .then(([classesData, teachersData]) => {
        setClasses(classesData);
        setTeachers(teachersData);
      })
      .catch((err) => setError(extractErrorMessage(err)))
      .finally(() => setIsLoading(false));
  }

  useEffect(refresh, []);

  return (
    <div>
      <div className="page-header">
        <h1>Classes</h1>
        <button type="button" className="btn" onClick={() => setEditingClass("new")}>
          + New Class
        </button>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {isLoading ? (
        <p>Loading...</p>
      ) : classes.length === 0 ? (
        <div className="empty-state">No classes found.</div>
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Class name</th>
                <th>Teacher</th>
                <th>Students</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {classes.map((cls) => (
                <tr key={cls.classId}>
                  <td>{cls.className}</td>
                  <td>{cls.teacherName}</td>
                  <td>{cls.studentCount}</td>
                  <td>
                    <button
                      type="button"
                      className="btn btn--secondary btn--sm"
                      onClick={() => setEditingClass(cls)}
                    >
                      Edit
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {editingClass && (
        <ClassFormModal
          classToEdit={editingClass === "new" ? null : editingClass}
          teachers={teachers}
          onClose={() => setEditingClass(null)}
          onSaved={() => {
            setEditingClass(null);
            refresh();
          }}
        />
      )}
    </div>
  );
}

function ClassFormModal({
  classToEdit,
  teachers,
  onClose,
  onSaved,
}: {
  classToEdit: ClassDto | null;
  teachers: TeacherDto[];
  onClose: () => void;
  onSaved: () => void;
}) {
  const [className, setClassName] = useState(classToEdit?.className ?? "");
  const [teacherId, setTeacherId] = useState<string>(
    classToEdit ? String(classToEdit.teacherId) : ""
  );
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    setIsSubmitting(true);
    try {
      const dto = { className, teacherId: Number(teacherId) };
      if (classToEdit) {
        await updateClass(classToEdit.classId, dto);
      } else {
        await createClass(dto);
      }
      onSaved();
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal title={classToEdit ? "Edit Class" : "Create Class"} onClose={onClose}>
      <form onSubmit={handleSubmit}>
        {error && <div className="alert alert--error">{error}</div>}

        <div className="form-field">
          <label htmlFor="className">Class name</label>
          <input
            id="className"
            value={className}
            onChange={(e) => setClassName(e.target.value)}
            required
          />
        </div>

        <div className="form-field">
          <label htmlFor="teacherId">Teacher</label>
          <select
            id="teacherId"
            value={teacherId}
            onChange={(e) => setTeacherId(e.target.value)}
            required
          >
            <option value="" disabled>
              Select a teacher
            </option>
            {teachers.map((teacher) => (
              <option key={teacher.teacherId} value={teacher.teacherId}>
                {teacher.fullName}
              </option>
            ))}
          </select>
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
