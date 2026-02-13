import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { api } from "@/api/client";
import type { CreateValuationRequest, UpdateStatusRequest } from "@/types";

const QUERY_KEY = ["valuationRequests"] as const;

export function useValuationRequests() {
  return useQuery({
    queryKey: QUERY_KEY,
    queryFn: api.getValuationRequests,
  });
}

export function useCreateValuationRequest() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateValuationRequest) =>
      api.createValuationRequest(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: QUERY_KEY });
    },
  });
}

export function useUpdateStatus() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: number; data: UpdateStatusRequest }) =>
      api.updateStatus(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: QUERY_KEY });
    },
  });
}
