import { apiClient } from "./client";
import type { TeacherDto } from "../types";

export async function getTeachers(): Promise<TeacherDto[]> {
  const { data } = await apiClient.get<TeacherDto[]>("/teacher");
  return data;
}

export async function deactivateTeacher(id: number): Promise<TeacherDto> {
  const { data } = await apiClient.get<TeacherDto>(`/teacher/${id}/deactivate`);
  return data;
}
