import { useState, useMemo } from "react";
import { useValuationRequests } from "@/hooks/useValuationRequests";
import { StatusBadge } from "@/components/StatusBadge";
import { UpdateStatusButton } from "@/components/UpdateStatusButton";
import { CreateValuationRequestDialog } from "@/components/CreateValuationRequestDialog";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Skeleton } from "@/components/ui/skeleton";
import { formatCurrency, formatDate } from "@/lib/utils";
import { Plus, ArrowUpDown, Search, AlertCircle } from "lucide-react";
import type { ValuationRequest } from "@/types";

type SortKey = keyof Pick<
  ValuationRequest,
  "propertyAddress" | "propertyTypeName" | "requestedValue" | "status" | "requestDate"
>;

interface SortState {
  key: SortKey;
  direction: "asc" | "desc";
}

export function ValuationRequestList() {
  const { data: requests, isLoading, error } = useValuationRequests();
  const [createOpen, setCreateOpen] = useState(false);
  const [search, setSearch] = useState("");
  const [sort, setSort] = useState<SortState>({ key: "requestDate", direction: "desc" });

  const filteredAndSorted = useMemo(() => {
    if (!requests) return [];

    let filtered = requests;
    if (search.trim()) {
      const term = search.toLowerCase();
      filtered = requests.filter(
        (r) =>
          r.propertyAddress.toLowerCase().includes(term) ||
          r.propertyTypeName.toLowerCase().includes(term)
      );
    }

    return [...filtered].sort((a, b) => {
      const aVal = a[sort.key];
      const bVal = b[sort.key];
      const direction = sort.direction === "asc" ? 1 : -1;

      if (typeof aVal === "number" && typeof bVal === "number") {
        return (aVal - bVal) * direction;
      }
      return String(aVal).localeCompare(String(bVal)) * direction;
    });
  }, [requests, search, sort]);

  const toggleSort = (key: SortKey) => {
    setSort((prev) =>
      prev.key === key
        ? { key, direction: prev.direction === "asc" ? "desc" : "asc" }
        : { key, direction: "asc" }
    );
  };

  const SortHeader = ({ column, label }: { column: SortKey; label: string }) => (
    <th
      className="h-12 px-4 text-left align-middle font-medium text-muted-foreground cursor-pointer hover:text-foreground select-none"
      onClick={() => toggleSort(column)}
    >
      <span className="inline-flex items-center gap-1">
        {label}
        <ArrowUpDown className="h-3 w-3" />
      </span>
    </th>
  );

  if (error) {
    return (
      <div className="flex flex-col items-center justify-center gap-2 py-16 text-destructive">
        <AlertCircle className="h-8 w-8" />
        <p className="text-lg font-medium">Failed to load valuation requests</p>
        <p className="text-sm text-muted-foreground">
          Please check that the API server is running and try again.
        </p>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      {/* Toolbar */}
      <div className="flex items-center justify-between gap-4">
        <div className="relative flex-1 max-w-sm">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
          <Input
            placeholder="Search by address or type..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="pl-9"
          />
        </div>
        <Button onClick={() => setCreateOpen(true)}>
          <Plus className="h-4 w-4" />
          New Request
        </Button>
      </div>

      {/* Table */}
      <div className="rounded-md border overflow-x-auto">
        <table className="w-full caption-bottom text-sm">
          <thead className="border-b bg-muted/50">
            <tr>
              <SortHeader column="propertyAddress" label="Property Address" />
              <SortHeader column="propertyTypeName" label="Property Type" />
              <SortHeader column="requestedValue" label="Requested Value" />
              <SortHeader column="status" label="Status" />
              <SortHeader column="requestDate" label="Request Date" />
              <th className="h-12 px-4 text-left align-middle font-medium text-muted-foreground">
                Actions
              </th>
            </tr>
          </thead>
          <tbody>
            {isLoading &&
              Array.from({ length: 5 }).map((_, i) => (
                <tr key={i} className="border-b">
                  {Array.from({ length: 6 }).map((_, j) => (
                    <td key={j} className="p-4">
                      <Skeleton className="h-5 w-full" />
                    </td>
                  ))}
                </tr>
              ))}

            {!isLoading && filteredAndSorted.length === 0 && (
              <tr>
                <td colSpan={6} className="h-24 text-center text-muted-foreground">
                  {search ? "No results match your search." : "No valuation requests yet."}
                </td>
              </tr>
            )}

            {filteredAndSorted.map((request) => (
              <tr key={request.id} className="border-b hover:bg-muted/50 transition-colors">
                <td className="p-4 font-medium">{request.propertyAddress}</td>
                <td className="p-4">{request.propertyTypeName}</td>
                <td className="p-4 tabular-nums">{formatCurrency(request.requestedValue)}</td>
                <td className="p-4">
                  <StatusBadge status={request.status} />
                </td>
                <td className="p-4 tabular-nums">{formatDate(request.requestDate)}</td>
                <td className="p-4">
                  <UpdateStatusButton request={request} />
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <CreateValuationRequestDialog open={createOpen} onOpenChange={setCreateOpen} />
    </div>
  );
}
