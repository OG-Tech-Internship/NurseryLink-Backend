export const PrivilegeNames = {
  ManageTeachers: "ManageTeachers",
  ManageStudents: "ManageStudents",
  ManageParents: "ManageParents",
  ViewReports: "ViewReports",
  ManageAdmins: "ManageAdmins",
} as const;

export type Privilege = (typeof PrivilegeNames)[keyof typeof PrivilegeNames];

export interface LoginDto {
  userName: string;
  password: string;
}

export interface RegisterDto {
  name: string;
  userName: string;
  email: string;
  password: string;
  role: "Teacher" | "Parent";
}

export interface AuthResponseDto {
  isSuccess: boolean;
  message: string;
  token?: string;
  expiresAt?: string;
}

export interface AdminDto {
  adminId: number;
  accountId: number;
  name: string;
  userName: string;
  email: string;
  isActive: boolean;
  createdByAdminId: number | null;
  createdByAdminName: string | null;
  privileges: string[];
}

export interface CreateAdminDto {
  name: string;
  userName: string;
  email: string;
  password: string;
  privileges: string[];
}

export interface TeacherDto {
  teacherId: number;
  accountId: number;
  username: string;
  fullName: string;
  isActive: boolean;
}

export interface StudentDto {
  studentId: number;
  fullName: string;
  dateOfBirth: string;
  studentCode: string;
  classId: number;
  className: string;
}

export interface CreateStudentDto {
  fullName: string;
  dateOfBirth: string;
  studentCode: string;
  classId: number;
}

export interface UpdateStudentDto {
  fullName: string;
  dateOfBirth: string;
}

export interface TransferStudentDto {
  classId: number;
}

export interface ClassDto {
  classId: number;
  className: string;
  teacherId: number;
  teacherName: string;
  studentCount: number;
}

export interface ClassRequestDto {
  className: string;
  teacherId: number;
}

export interface AdminDashboardDto {
  date: string;
  totalStudents: number;
  totalTeachers: number;
  presentToday: number;
  feverAlertsToday: number;
  mealRefusalsToday: number;
  totalMealLogs: number;
  notificationsSentToday: number;
}

export interface ApiErrorBody {
  errors?: string[];
  Error?: string[];
  message?: string;
  Message?: string;
}
