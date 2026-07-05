import { apiClient } from "./apiClient";
import type { ApiResponse, Dashboard } from "@/types";

export const dashboardService = {
  async get(): Promise<Dashboard> {
    const { data } = await apiClient.get<ApiResponse<Dashboard>>("/dashboard");
    return data.data;
  },
};
