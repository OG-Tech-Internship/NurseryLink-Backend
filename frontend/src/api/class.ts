import { apiClient } from "./client";
import type { ClassDto, ClassRequestDto } from "../types";

export async function getClasses(): Promise<ClassDto[]> {
  const { data } = await apiClient.get<ClassDto[]>("/class");
  return data;
}

export async function createClass(dto: ClassRequestDto): Promise<ClassDto> {
  const { data } = await apiClient.post<ClassDto>("/class", dto);
  return data;
}

export async function updateClass(id: number, dto: ClassRequestDto): Promise<ClassDto> {
  const { data } = await apiClient.put<ClassDto>(`/class/${id}`, dto);
  return data;
}
