import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Dialog, DialogHeader, DialogTitle, DialogDescription } from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Select } from "@/components/ui/select";
import { Label } from "@/components/ui/label";
import { usePropertyTypes } from "@/hooks/usePropertyTypes";
import { useCreateValuationRequest } from "@/hooks/useValuationRequests";
import { ApiError } from "@/api/client";
import { Loader2 } from "lucide-react";

const schema = z.object({
  propertyAddress: z
    .string()
    .min(1, "Property address is required.")
    .max(200, "Property address must not exceed 200 characters."),
  propertyTypeId: z.coerce.number().int().gt(0, "Property type is required."),
  requestedValue: z.coerce.number().gt(0, "Requested value must be greater than 0."),
  remarks: z
    .string()
    .max(500, "Remarks must not exceed 500 characters.")
    .optional()
    .transform((v) => (v === "" ? undefined : v)),
});

type FormValues = z.infer<typeof schema>;

interface CreateValuationRequestDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function CreateValuationRequestDialog({
  open,
  onOpenChange,
}: CreateValuationRequestDialogProps) {
  const { data: propertyTypes, isLoading: typesLoading } = usePropertyTypes();
  const createMutation = useCreateValuationRequest();

  const {
    register,
    handleSubmit,
    reset,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      propertyAddress: "",
      propertyTypeId: 0,
      requestedValue: 0,
      remarks: "",
    },
  });

  const onSubmit = async (data: FormValues) => {
    try {
      await createMutation.mutateAsync(data);
      reset();
      onOpenChange(false);
    } catch (err) {
      if (err instanceof ApiError && err.problemDetails.errors) {
        for (const [field, messages] of Object.entries(err.problemDetails.errors)) {
          const fieldName = field.charAt(0).toLowerCase() + field.slice(1);
          setError(fieldName as keyof FormValues, {
            message: messages[0],
          });
        }
      } else if (err instanceof ApiError) {
        setError("root", { message: err.message });
      }
    }
  };

  const handleClose = (isOpen: boolean) => {
    if (!isOpen) reset();
    onOpenChange(isOpen);
  };

  return (
    <Dialog open={open} onOpenChange={handleClose}>
      <DialogHeader>
        <DialogTitle>Create Valuation Request</DialogTitle>
        <DialogDescription>
          Fill in the details below to create a new property valuation request.
        </DialogDescription>
      </DialogHeader>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        {errors.root && (
          <div className="rounded-md bg-destructive/10 p-3 text-sm text-destructive">
            {errors.root.message}
          </div>
        )}

        <div className="space-y-2">
          <Label htmlFor="propertyAddress">Property Address</Label>
          <Input
            id="propertyAddress"
            placeholder="Enter property address"
            {...register("propertyAddress")}
          />
          {errors.propertyAddress && (
            <p className="text-sm text-destructive">{errors.propertyAddress.message}</p>
          )}
        </div>

        <div className="space-y-2">
          <Label htmlFor="propertyTypeId">Property Type</Label>
          <Select
            id="propertyTypeId"
            disabled={typesLoading}
            {...register("propertyTypeId")}
          >
            <option value="0">Select a property type</option>
            {propertyTypes?.map((pt) => (
              <option key={pt.id} value={pt.id}>
                {pt.name} ({pt.code})
              </option>
            ))}
          </Select>
          {errors.propertyTypeId && (
            <p className="text-sm text-destructive">{errors.propertyTypeId.message}</p>
          )}
        </div>

        <div className="space-y-2">
          <Label htmlFor="requestedValue">Requested Value ($)</Label>
          <Input
            id="requestedValue"
            type="number"
            step="0.01"
            min="0"
            placeholder="0.00"
            {...register("requestedValue")}
          />
          {errors.requestedValue && (
            <p className="text-sm text-destructive">{errors.requestedValue.message}</p>
          )}
        </div>

        <div className="space-y-2">
          <Label htmlFor="remarks">Remarks (optional)</Label>
          <Textarea
            id="remarks"
            placeholder="Add any additional notes..."
            {...register("remarks")}
          />
          {errors.remarks && (
            <p className="text-sm text-destructive">{errors.remarks.message}</p>
          )}
        </div>

        <div className="flex justify-end gap-2 pt-2">
          <Button type="button" variant="outline" onClick={() => handleClose(false)}>
            Cancel
          </Button>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting && <Loader2 className="h-4 w-4 animate-spin" />}
            Create Request
          </Button>
        </div>
      </form>
    </Dialog>
  );
}
