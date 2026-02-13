import type {
  PropertyType,
  ValuationRequest,
  CreateValuationRequest,
  UpdateStatusRequest,
  ProblemDetails,
} from "@/types";

const BASE_URL = "/api";

class ApiError extends Error {
  constructor(
    public status: number,
    public problemDetails: ProblemDetails
  ) {
    super(problemDetails.detail ?? problemDetails.title);
    this.name = "ApiError";
  }
}

async function request<T>(url: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${BASE_URL}${url}`, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });

  if (!response.ok) {
    const problem: ProblemDetails = await response.json();
    throw new ApiError(response.status, problem);
  }

  return response.json() as Promise<T>;
}

export const api = {
  getPropertyTypes: () => request<PropertyType[]>("/property-types"),

  getValuationRequests: () => request<ValuationRequest[]>("/valuation-requests"),

  getValuationRequest: (id: number) =>
    request<ValuationRequest>(`/valuation-requests/${id}`),

  createValuationRequest: (data: CreateValuationRequest) =>
    request<ValuationRequest>("/valuation-requests", {
      method: "POST",
      body: JSON.stringify(data),
    }),

  updateStatus: (id: number, data: UpdateStatusRequest) =>
    request<ValuationRequest>(`/valuation-requests/${id}/status`, {
      method: "PUT",
      body: JSON.stringify(data),
    }),
};

export { ApiError };
