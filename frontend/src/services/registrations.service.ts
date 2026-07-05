import { apiClient } from "./apiClient";
import type { ApiResponse, EventRegistration, PagedResult } from "@/types";

export const registrationsService = {
  async listForEvent(
    eventId: string,
    page = 1,
    pageSize = 10,
    search?: string
  ): Promise<PagedResult<EventRegistration>> {
    const { data } = await apiClient.get<ApiResponse<PagedResult<EventRegistration>>>(
      `/events/${eventId}/registrations`,
      { params: { page, pageSize, search } }
    );
    return data.data;
  },
};
