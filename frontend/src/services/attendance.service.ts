import { apiClient } from "./apiClient";
import type { ApiResponse, AttendanceRecord, PagedResult } from "@/types";

export const attendanceService = {
  async checkIn(qrToken: string, rollNumber: string): Promise<AttendanceRecord> {
    const { data } = await apiClient.post<ApiResponse<AttendanceRecord>>("/attendance/check-in", {
      qrToken,
      rollNumber,
    });
    return data.data;
  },

  async listForEvent(
    eventId: string,
    page = 1,
    pageSize = 50
  ): Promise<PagedResult<AttendanceRecord>> {
    const { data } = await apiClient.get<ApiResponse<PagedResult<AttendanceRecord>>>(
      `/attendance/events/${eventId}`,
      { params: { page, pageSize } }
    );
    return data.data;
  },
};
