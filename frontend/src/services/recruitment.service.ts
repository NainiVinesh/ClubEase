import { apiClient } from "./apiClient";
import type {
  ApiResponse,
  ApplicationStatus,
  PagedResult,
  RecruitmentApplication,
} from "@/types";

export const recruitmentService = {
  async listForClub(
    clubId: string,
    page = 1,
    pageSize = 10,
    search?: string
  ): Promise<PagedResult<RecruitmentApplication>> {
    const { data } = await apiClient.get<ApiResponse<PagedResult<RecruitmentApplication>>>(
      `/recruitment/clubs/${clubId}/applications`,
      { params: { page, pageSize, search } }
    );
    return data.data;
  },

  async updateStatus(
    id: string,
    status: ApplicationStatus
  ): Promise<RecruitmentApplication> {
    const { data } = await apiClient.put<ApiResponse<RecruitmentApplication>>(
      `/recruitment/applications/${id}/status`,
      { status }
    );
    return data.data;
  },
};
