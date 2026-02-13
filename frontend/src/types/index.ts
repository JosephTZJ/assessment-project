export interface PropertyType {
  id: number;
  name: string;
  code: string;
}

export interface ValuationRequest {
  id: number;
  propertyAddress: string;
  propertyTypeId: number;
  propertyTypeName: string;
  requestedValue: number;
  status: "Draft" | "Submitted" | "InProgress";
  requestDate: string;
  remarks: string | null;
}

export interface CreateValuationRequest {
  propertyAddress: string;
  propertyTypeId: number;
  requestedValue: number;
  remarks?: string;
}

export interface UpdateStatusRequest {
  status: "Submitted" | "InProgress";
}

export interface ProblemDetails {
  title: string;
  detail?: string;
  status: number;
  errors?: Record<string, string[]>;
}
