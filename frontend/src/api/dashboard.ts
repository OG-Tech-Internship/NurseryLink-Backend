import { apiClient } from "./client";
import type { AdminDashboardDto } from "../types";

export async function getDashboard(): Promise<AdminDashboardDto> {
  const { data } = await apiClient.get<AdminDashboardDto>("/dashboard");
  return data;
}
