import { useState } from "react";
import { Button } from "@/components/ui/button";
import { Dialog, DialogHeader, DialogTitle, DialogDescription } from "@/components/ui/dialog";
import { useUpdateStatus } from "@/hooks/useValuationRequests";
import { ApiError } from "@/api/client";
import type { ValuationRequest, UpdateStatusRequest } from "@/types";
import { Loader2, ArrowRight } from "lucide-react";

interface UpdateStatusButtonProps {
  request: ValuationRequest;
}

const transitionConfig: Record<
  string,
  { label: string; nextStatus: UpdateStatusRequest["status"]; description: string } | null
> = {
  Draft: {
    label: "Submit",
    nextStatus: "Submitted",
    description: "This will submit the valuation request for review. This action cannot be undone.",
  },
  Submitted: {
    label: "Start Processing",
    nextStatus: "InProgress",
    description: "This will mark the request as in progress. This action cannot be undone.",
  },
  InProgress: null, // Final state
};

export function UpdateStatusButton({ request }: UpdateStatusButtonProps) {
  const [confirmOpen, setConfirmOpen] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const updateMutation = useUpdateStatus();

  const config = transitionConfig[request.status];
  if (!config) return null; // No action for final state

  const handleConfirm = async () => {
    setError(null);
    try {
      await updateMutation.mutateAsync({
        id: request.id,
        data: { status: config.nextStatus },
      });
      setConfirmOpen(false);
    } catch (err) {
      if (err instanceof ApiError) {
        setError(err.message);
      } else {
        setError("An unexpected error occurred.");
      }
    }
  };

  return (
    <>
      <Button
        variant="outline"
        size="sm"
        onClick={() => setConfirmOpen(true)}
      >
        {config.label}
        <ArrowRight className="h-3 w-3" />
      </Button>

      <Dialog open={confirmOpen} onOpenChange={setConfirmOpen}>
        <DialogHeader>
          <DialogTitle>Confirm Status Update</DialogTitle>
          <DialogDescription>{config.description}</DialogDescription>
        </DialogHeader>

        {error && (
          <div className="rounded-md bg-destructive/10 p-3 text-sm text-destructive mb-4">
            {error}
          </div>
        )}

        <div className="rounded-md bg-muted p-3 mb-4 text-sm">
          <p>
            <span className="font-medium">Request:</span> {request.propertyAddress}
          </p>
          <p className="mt-1">
            <span className="font-medium">Status change:</span>{" "}
            {request.status} <ArrowRight className="inline h-3 w-3" /> {config.nextStatus}
          </p>
        </div>

        <div className="flex justify-end gap-2">
          <Button variant="outline" onClick={() => setConfirmOpen(false)}>
            Cancel
          </Button>
          <Button onClick={handleConfirm} disabled={updateMutation.isPending}>
            {updateMutation.isPending && <Loader2 className="h-4 w-4 animate-spin" />}
            Confirm
          </Button>
        </div>
      </Dialog>
    </>
  );
}
