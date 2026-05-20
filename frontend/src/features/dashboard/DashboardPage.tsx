import { useQuery } from "@tanstack/react-query";
import { Activity, CheckCircle2, CircleDashed, FolderKanban, GitBranch, ShieldAlert } from "lucide-react";
import { dashboardApi } from "@/api/dashboardApi";
import { BucketBarChart, BucketPieChart } from "@/components/charts/BucketChart";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import { formatDate, percent } from "@/lib/utils";

const metricIcons = [FolderKanban, Activity, CheckCircle2, CircleDashed, GitBranch, ShieldAlert];

export function DashboardPage() {
  const { data, isLoading, error } = useQuery({ queryKey: ["dashboard"], queryFn: dashboardApi.get });

  if (isLoading) return <LoadingState label="Loading dashboard" />;
  if (error) return <p className="text-sm text-destructive">{error.message}</p>;
  if (!data) return null;

  const metrics = [
    { label: "Projects", value: data.totalProjects },
    { label: "Requirements", value: data.totalRequirements },
    { label: "Approved", value: data.approvedRequirements },
    { label: "In Review", value: data.requirementsInReview },
    { label: "Orphans", value: data.orphanRequirements },
    { label: "Unverified", value: data.unverifiedRequirements },
  ];

  return (
    <>
      <PageHeader
        title="Dashboard"
        description="Portfolio health, requirements status, traceability coverage, and recent controlled changes."
      />
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-6">
        {metrics.map((metric, index) => {
          const Icon = metricIcons[index];
          return (
            <Card key={metric.label}>
              <CardContent className="p-4">
                <div className="flex items-center justify-between">
                  <div className="text-sm text-muted-foreground">{metric.label}</div>
                  <Icon className="h-4 w-4 text-primary" />
                </div>
                <div className="mt-3 text-3xl font-semibold">{metric.value}</div>
              </CardContent>
            </Card>
          );
        })}
      </div>

      <div className="mt-4 grid gap-4 lg:grid-cols-[1fr_1fr_320px]">
        <Card>
          <CardHeader>
            <CardTitle>Requirements By Status</CardTitle>
          </CardHeader>
          <CardContent>
            <BucketBarChart data={data.requirementsByStatus} />
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle>Requirements By Priority</CardTitle>
          </CardHeader>
          <CardContent>
            <BucketBarChart data={data.requirementsByPriority} />
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle>Coverage</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div>
              <div className="flex justify-between text-sm">
                <span>Traceability</span>
                <span className="font-medium">{percent(data.traceabilityCoverage)}</span>
              </div>
              <div className="mt-2 h-2 rounded-full bg-muted">
                <div className="h-2 rounded-full bg-primary" style={{ width: `${data.traceabilityCoverage}%` }} />
              </div>
            </div>
            <div>
              <div className="flex justify-between text-sm">
                <span>Verification</span>
                <span className="font-medium">{percent(data.verificationCoverage)}</span>
              </div>
              <div className="mt-2 h-2 rounded-full bg-muted">
                <div className="h-2 rounded-full bg-emerald-600" style={{ width: `${data.verificationCoverage}%` }} />
              </div>
            </div>
            <BucketPieChart data={data.requirementsByType} />
          </CardContent>
        </Card>
      </div>

      <Card className="mt-4">
        <CardHeader>
          <CardTitle>Recent Changes</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
          <Table>
            <THead>
              <TR>
                <TH>Requirement</TH>
                <TH>Version</TH>
                <TH>Reason</TH>
                <TH>Changed By</TH>
                <TH>Date</TH>
              </TR>
            </THead>
            <TBody>
              {data.recentChanges.map((item) => (
                <TR key={item.id}>
                  <TD className="font-medium">{item.requirementCode}</TD>
                  <TD>
                    <Badge>v{item.version}</Badge>
                  </TD>
                  <TD>{item.changeReason ?? "-"}</TD>
                  <TD>{item.changedByName ?? "-"}</TD>
                  <TD>{formatDate(item.changedAt)}</TD>
                </TR>
              ))}
            </TBody>
          </Table>
        </CardContent>
      </Card>
    </>
  );
}
