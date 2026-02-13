import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { ValuationRequestList } from "@/components/ValuationRequestList";

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      refetchOnWindowFocus: false,
    },
  },
});

export function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <div className="min-h-screen bg-background">
        <header className="border-b">
          <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-4">
            <h1 className="text-2xl font-bold tracking-tight">
              Property Valuation System
            </h1>
            <p className="text-sm text-muted-foreground mt-1">
              Manage and track property valuation requests
            </p>
          </div>
        </header>

        <main className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-8">
          <ValuationRequestList />
        </main>
      </div>
    </QueryClientProvider>
  );
}
