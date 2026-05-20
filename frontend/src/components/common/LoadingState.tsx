export function LoadingState({ label = "Loading" }: { label?: string }) {
  return (
    <div className="flex min-h-40 items-center justify-center text-sm text-muted-foreground">
      <span className="mr-2 h-2 w-2 animate-pulse rounded-full bg-primary" />
      {label}
    </div>
  );
}
