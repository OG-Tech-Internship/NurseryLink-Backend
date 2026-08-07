import axios from "axios";
import type { ApiErrorBody } from "../types";

export const TOKEN_STORAGE_KEY = "nurserylink_token";

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_STORAGE_KEY);
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem(TOKEN_STORAGE_KEY);
      if (window.location.pathname !== "/login") {
        window.location.assign("/login");
      }
    }
    return Promise.reject(error);
  }
);

export function extractErrorMessage(error: unknown): string {
  if (axios.isAxiosError<ApiErrorBody>(error)) {
    const data = error.response?.data;
    if (data?.errors?.length) return data.errors.join(", ");
    if (data?.Error?.length) return data.Error.join(", ");
    if (data?.message) return data.message;
    if (data?.Message) return data.Message;
    if (error.message) return error.message;
  }
  return "Something went wrong";
}
