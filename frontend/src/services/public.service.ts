import { apiClient } from "./apiClient";
import type {
  ApiResponse,
  Club,
  EventRegistration,
  PagedResult,
  PublicEvent,
  RecruitmentApplication,
} from "@/types";

export interface RegisterFormValues {
  name: string;
  rollNumber: string;
  branch: string;
  year: number;
  email: string;
  phone: string;
}

export interface ApplyFormValues extends RegisterFormValues {
  interestedDomain: string;
  whyJoin: string;
}

export const publicService = {
  async events(page = 1, pageSize = 12, search?: string): Promise<PagedResult<PublicEvent>> {
    const { data } = await apiClient.get<ApiResponse<PagedResult<PublicEvent>>>("/public/events", {
      params: { page, pageSize, search },
    });
    return data.data;
  },

  async event(id: string): Promise<PublicEvent> {
    const { data } = await apiClient.get<ApiResponse<PublicEvent>>(`/public/events/${id}`);
    return data.data;
  },

  async register(eventId: string, values: RegisterFormValues): Promise<EventRegistration> {
    const { data } = await apiClient.post<ApiResponse<EventRegistration>>(
      `/public/events/${eventId}/register`,
      values
    );
    return data.data;
  },

  async clubs(): Promise<Club[]> {
    const { data } = await apiClient.get<ApiResponse<Club[]>>("/public/clubs");
    return data.data;
  },

  async apply(clubId: string, values: ApplyFormValues): Promise<RecruitmentApplication> {
    const { data } = await apiClient.post<ApiResponse<RecruitmentApplication>>(
      `/public/clubs/${clubId}/apply`,
      values
    );
    return data.data;
  },
};
