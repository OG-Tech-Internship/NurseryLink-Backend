import { apiClient } from "./client";
import type { AdminDto, CreateAdminDto } from "../types";

export async function getAdmins(): Promise<AdminDto[]> {
  const { data } = await apiClient.get<AdminDto[]>("/admin");
  return data;
}

export async function getPrivileges(): Promise<string[]> {
  const { data } = await apiClient.get<string[]>("/admin/privileges");
  return data;
}

export async function createAdmin(dto: CreateAdminDto): Promise<AdminDto> {
  const { data } = await apiClient.post<AdminDto>("/admin", dto);
  return data;
}
