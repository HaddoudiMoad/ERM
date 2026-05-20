import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { LockKeyhole, ShieldCheck } from "lucide-react";
import { useForm } from "react-hook-form";
import { useLocation, useNavigate } from "react-router-dom";
import { z } from "zod";
import { authApi } from "@/api/authApi";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useAuthStore } from "@/features/auth/authStore";

const loginSchema = z.object({
  email: z.string().email(),
  password: z.string().min(6),
});

type LoginForm = z.infer<typeof loginSchema>;

export function LoginPage() {
  const navigate = useNavigate();
  const location = useLocation();
  const setSession = useAuthStore((state) => state.setSession);
  const from = (location.state as { from?: { pathname?: string } } | null)?.from?.pathname ?? "/dashboard";

  const form = useForm<LoginForm>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "admin@erm.local",
      password: "Admin123!",
    },
  });

  const mutation = useMutation({
    mutationFn: authApi.login,
    onSuccess: (session) => {
      setSession(session.token, session.user);
      navigate(from, { replace: true });
    },
  });

  return (
    <main className="grid min-h-screen bg-background lg:grid-cols-[1fr_440px]">
      <section className="relative hidden overflow-hidden border-r bg-slate-900 lg:block">
        <div className="absolute inset-0 bg-[linear-gradient(135deg,rgba(15,118,110,0.92),rgba(15,23,42,0.95)),url('https://images.unsplash.com/photo-1581092921461-eab62e97a780?auto=format&fit=crop&w=1600&q=80')] bg-cover bg-center" />
        <div className="relative flex h-full flex-col justify-between p-10 text-white">
          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-md bg-white/15">
              <ShieldCheck className="h-5 w-5" />
            </div>
            <div>
              <div className="font-semibold">ERM Workspace</div>
              <div className="text-sm text-white/70">Requirements, traceability, review</div>
            </div>
          </div>
          <div className="max-w-2xl">
            <h1 className="text-4xl font-semibold leading-tight tracking-normal">Engineering Requirements Management</h1>
            <p className="mt-4 text-lg text-white/78">
              Control hierarchy, change impact, verification coverage, and baseline readiness from one structured workspace.
            </p>
          </div>
        </div>
      </section>
      <section className="flex items-center justify-center p-6">
        <Card className="w-full max-w-md">
          <CardHeader>
            <div className="mb-3 flex h-10 w-10 items-center justify-center rounded-md bg-primary text-primary-foreground">
              <LockKeyhole className="h-5 w-5" />
            </div>
            <CardTitle>Sign in</CardTitle>
            <CardDescription>Use the seeded admin account for the first run.</CardDescription>
          </CardHeader>
          <CardContent>
            <form
              className="space-y-4"
              onSubmit={form.handleSubmit((values) => mutation.mutate(values))}
            >
              <div className="space-y-2">
                <Label htmlFor="email">Email</Label>
                <Input id="email" autoComplete="email" {...form.register("email")} />
                {form.formState.errors.email ? <p className="text-xs text-destructive">{form.formState.errors.email.message}</p> : null}
              </div>
              <div className="space-y-2">
                <Label htmlFor="password">Password</Label>
                <Input id="password" type="password" autoComplete="current-password" {...form.register("password")} />
                {form.formState.errors.password ? <p className="text-xs text-destructive">{form.formState.errors.password.message}</p> : null}
              </div>
              {mutation.error ? <p className="rounded-md bg-destructive/10 p-3 text-sm text-destructive">{mutation.error.message}</p> : null}
              <Button className="w-full" disabled={mutation.isPending}>
                {mutation.isPending ? "Signing in" : "Login"}
              </Button>
            </form>
          </CardContent>
        </Card>
      </section>
    </main>
  );
}
