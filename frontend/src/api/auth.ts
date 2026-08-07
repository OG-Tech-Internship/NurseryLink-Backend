import { apiClient } from "./client";
import type { AuthResponseDto, LoginDto, RegisterDto } from "../types";

export async function login(dto: LoginDto): Promise<AuthResponseDto> {
  const { data } = await apiClient.post<AuthResponseDto>("/auth/login", dto);
  return data;
}

export async function register(dto: RegisterDto): Promise<AuthResponseDto> {
  const { data } = await apiClient.post<AuthResponseDto>("/auth/register", dto);
  return data;
}
