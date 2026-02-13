import { useQuery } from "@tanstack/react-query";
import { api } from "@/api/client";

export function usePropertyTypes() {
  return useQuery({
    queryKey: ["propertyTypes"],
    queryFn: api.getPropertyTypes,
    staleTime: 5 * 60 * 1000, // Property types rarely change
  });
}
