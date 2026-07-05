import { apiClient } from "./apiClient";
import type { ApiResponse, Club, PagedResult } from "@/types";

export interface ClubFormValues {
  name: string;
  description: string;
  category: string;
}

export const clubsService = {
  async list(page = 1, pageSize = 10, search?: string): Promise<PagedResult<Club>> {
    const { data } = await apiClient.get<ApiResponse<PagedResult<Club>>>("/clubs", {
      params: { page, pageSize, search },
    });
    return data.data;
  },

  async get(id: string): Promise<Club> {
    const { data } = await apiClient.get<ApiResponse<Club>>(`/clubs/${id}`);
    return data.data;
  },

  async create(values: ClubFormValues): Promise<Club> {
    const { data } = await apiClient.post<ApiResponse<Club>>("/clubs", values);
    return data.data;
  },

  async update(id: string, values: ClubFormValues): Promise<Club> {
    const { data } = await apiClient.put<ApiResponse<Club>>(`/clubs/${id}`, values);
    return data.data;
  },

  async remove(id: string): Promise<void> {
    await apiClient.delete(`/clubs/${id}`);
  },

  async approve(id: string): Promise<Club> {
    const { data } = await apiClient.post<ApiResponse<Club>>(`/clubs/${id}/approve`);
    return data.data;
  },

  async reject(id: string, reason: string): Promise<Club> {
    const { data } = await apiClient.post<ApiResponse<Club>>(`/clubs/${id}/reject`, { reason });
    return data.data;
  },
};
