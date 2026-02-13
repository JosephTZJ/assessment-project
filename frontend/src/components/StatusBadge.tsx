import { Badge } from "@/components/ui/badge";
import type { ValuationRequest } from "@/types";

interface StatusBadgeProps {
  status: ValuationRequest["status"];
}

const statusConfig = {
  Draft: { variant: "draft" as const, label: "Draft" },
  Submitted: { variant: "submitted" as const, label: "Submitted" },
  InProgress: { variant: "inProgress" as const, label: "In Progress" },
} as const;

export function StatusBadge({ status }: StatusBadgeProps) {
  const config = statusConfig[status];
  return <Badge variant={config.variant}>{config.label}</Badge>;
}
