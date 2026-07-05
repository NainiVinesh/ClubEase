import { apiClient } from "./apiClient";
import type {
  ApiResponse,
  EventItem,
  EventQr,
  EventStatus,
  PagedResult,
} from "@/types";

export interface EventFormValues {
  title: string;
  description: string;
  category: string;
  venue: string;
  startDate: string;
  endDate: string;
  registrationDeadline: string;
  maxParticipants: number;
  posterImageUrl?: string | null;
}

export const eventsService = {
  async list(
    page = 1,
    pageSize = 10,
    status?: EventStatus,
    search?: string
  ): Promise<PagedResult<EventItem>> {
    const { data } = await apiClient.get<ApiResponse<PagedResult<EventItem>>>("/events", {
      params: { page, pageSize, status, search },
    });
    return data.data;
  },

  async get(id: string): Promise<EventItem> {
    const { data } = await apiClient.get<ApiResponse<EventItem>>(`/events/${id}`);
    return data.data;
  },

  async create(values: EventFormValues): Promise<EventItem> {
    const { data } = await apiClient.post<ApiResponse<EventItem>>("/events", values);
    return data.data;
  },

  async update(id: string, values: EventFormValues): Promise<EventItem> {
    const { data } = await apiClient.put<ApiResponse<EventItem>>(`/events/${id}`, values);
    return data.data;
  },

  async remove(id: string): Promise<void> {
    await apiClient.delete(`/events/${id}`);
  },

  transition(id: string, action: EventTransition, reason?: string) {
    return apiClient
      .post<ApiResponse<EventItem>>(`/events/${id}/${action}`, reason ? { reason } : undefined)
      .then((r) => r.data.data);
  },

  async qr(id: string): Promise<EventQr> {
    const { data } = await apiClient.get<ApiResponse<EventQr>>(`/events/${id}/qr`);
    return data.data;
  },
};

export type EventTransition =
  | "submit"
  | "faculty-approve"
  | "faculty-reject"
  | "director-approve"
  | "director-reject"
  | "complete";
