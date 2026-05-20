import { createBrowserRouter, Navigate } from "react-router-dom";
import { ProtectedRoute } from "@/app/ProtectedRoute";
import { LoginPage } from "@/features/auth/LoginPage";
import { BaselinesPage } from "@/features/baselines/BaselinesPage";
import { DashboardPage } from "@/features/dashboard/DashboardPage";
import { ModulePage } from "@/features/modules/ModulePage";
import { ProjectDetailPage } from "@/features/projects/ProjectDetailPage";
import { ProjectsPage } from "@/features/projects/ProjectsPage";
import { RequirementDetailPage } from "@/features/requirements/RequirementDetailPage";
import { ReviewsPage } from "@/features/reviews/ReviewsPage";
import { SettingsPage } from "@/features/settings/SettingsPage";
import { TestCasesPage } from "@/features/test-cases/TestCasesPage";
import { TraceabilityPage } from "@/features/traceability/TraceabilityPage";

export const router = createBrowserRouter([
  { path: "/", element: <Navigate to="/dashboard" replace /> },
  { path: "/login", element: <LoginPage /> },
  {
    element: <ProtectedRoute />,
    children: [
      { path: "/dashboard", element: <DashboardPage /> },
      { path: "/projects", element: <ProjectsPage /> },
      { path: "/projects/:projectId", element: <ProjectDetailPage /> },
      { path: "/projects/:projectId/modules/:moduleId", element: <ModulePage /> },
      { path: "/requirements/:requirementId", element: <RequirementDetailPage /> },
      { path: "/traceability", element: <TraceabilityPage /> },
      { path: "/baselines", element: <BaselinesPage /> },
      { path: "/reviews", element: <ReviewsPage /> },
      { path: "/test-cases", element: <TestCasesPage /> },
      { path: "/settings", element: <SettingsPage /> },
    ],
  },
]);
