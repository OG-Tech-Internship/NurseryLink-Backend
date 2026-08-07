import { apiClient } from "./client";
import type { CreateStudentDto, StudentDto, TransferStudentDto, UpdateStudentDto } from "../types";

export async function getStudents(classId?: number): Promise<StudentDto[]> {
  const { data } = await apiClient.get<StudentDto[]>("/student", {
    params: classId ? { classId } : undefined,
  });
  return data;
}

export async function createStudent(dto: CreateStudentDto): Promise<StudentDto> {
  const { data } = await apiClient.post<StudentDto>("/student", dto);
  return data;
}

export async function updateStudent(id: number, dto: UpdateStudentDto): Promise<StudentDto> {
  const { data } = await apiClient.put<StudentDto>(`/student/${id}`, dto);
  return data;
}

export async function transferStudent(id: number, dto: TransferStudentDto): Promise<StudentDto> {
  const { data } = await apiClient.patch<StudentDto>(`/student/${id}/transfer`, dto);
  return data;
}
