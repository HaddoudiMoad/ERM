import { NavLink, useNavigate } from "react-router-dom";
import type { ReactNode } from "react";
import {
  BarChart3,
  Bell,
  Boxes,
  ClipboardCheck,
  FileClock,
  FolderKanban,
  GitBranch,
  LogOut,
  Moon,
  Search,
  Settings,
  ShieldCheck,
  Sun,
  TestTube2,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { useAuthStore } from "@/features/auth/authStore";
import { cn } from "@/lib/utils";

const navItems = [
  { to: "/dashboard", label: "Dashboard", icon: BarChart3 },
  { to: "/projects", label: "Projects", icon: FolderKanban },
  { to: "/traceability", label: "Traceability", icon: GitBranch },
  { to: "/baselines", label: "Baselines", icon: FileClock },
  { to: "/reviews", label: "Reviews", icon: ClipboardCheck },
  { to: "/test-cases", label: "Test Cases", icon: TestTube2 },
  { to: "/settings", label: "Settings", icon: Settings },
];

export function AppShell({ children }: { children: ReactNode }) {
  const user = useAuthStore((state) => state.user);
  const logout = useAuthStore((state) => state.logout);
  const navigate = useNavigate();

  const toggleTheme = () => {
    document.documentElement.classList.toggle("dark");
  };

  return (
    <div className="flex min-h-screen bg-background">
      <aside className="hidden w-64 shrink-0 border-r bg-card lg:block">
        <div className="flex h-16 items-center gap-3 border-b px-5">
          <div className="flex h-9 w-9 items-center justify-center rounded-md bg-primary text-primary-foreground">
            <ShieldCheck className="h-5 w-5" />
          </div>
          <div>
            <div className="text-sm font-semibold">ERM Workspace</div>
            <div className="text-xs text-muted-foreground">Engineering Requirements</div>
          </div>
        </div>
        <nav className="space-y-1 p-3">
          {navItems.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              className={({ isActive }) =>
                cn(
                  "flex h-10 items-center gap-3 rounded-md px-3 text-sm font-medium text-muted-foreground transition-colors hover:bg-muted hover:text-foreground",
                  isActive && "bg-accent text-accent-foreground",
                )
              }
            >
              <item.icon className="h-4 w-4" />
              {item.label}
            </NavLink>
          ))}
        </nav>
      </aside>
      <div className="flex min-w-0 flex-1 flex-col">
        <header className="sticky top-0 z-20 flex h-16 items-center gap-3 border-b bg-background/95 px-4 backdrop-blur lg:px-6">
          <div className="relative hidden max-w-md flex-1 md:block">
            <Search className="absolute left-3 top-2.5 h-4 w-4 text-muted-foreground" />
            <Input className="pl-9" placeholder="Search requirements, modules, projects" />
          </div>
          <div className="ml-auto flex items-center gap-2">
            <Button aria-label="Notifications" variant="ghost" size="icon">
              <Bell className="h-4 w-4" />
            </Button>
            <Button aria-label="Toggle theme" variant="ghost" size="icon" onClick={toggleTheme}>
              <Sun className="h-4 w-4 dark:hidden" />
              <Moon className="hidden h-4 w-4 dark:block" />
            </Button>
            <div className="hidden min-w-0 border-l pl-3 text-right sm:block">
              <div className="truncate text-sm font-medium">{user?.fullName ?? "User"}</div>
              <div className="text-xs text-muted-foreground">{user?.role ?? "Viewer"}</div>
            </div>
            <Button
              aria-label="Log out"
              variant="ghost"
              size="icon"
              onClick={() => {
                logout();
                navigate("/login");
              }}
            >
              <LogOut className="h-4 w-4" />
            </Button>
          </div>
        </header>
        <main className="min-w-0 flex-1 p-4 lg:p-6">
          <div className="mx-auto w-full max-w-[1480px]">{children}</div>
        </main>
      </div>
      <nav className="fixed bottom-0 left-0 right-0 z-30 grid grid-cols-5 border-t bg-card lg:hidden">
        {navItems.slice(0, 5).map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            className={({ isActive }) =>
              cn("flex h-14 flex-col items-center justify-center gap-1 text-[11px] text-muted-foreground", isActive && "text-primary")
            }
          >
            <item.icon className="h-4 w-4" />
            {item.label}
          </NavLink>
        ))}
      </nav>
    </div>
  );
}
