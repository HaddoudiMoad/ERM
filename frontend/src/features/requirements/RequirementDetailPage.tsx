import { useQuery } from "@tanstack/react-query";
import { ArrowLeft, GitBranch } from "lucide-react";
import { type ReactNode, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { linksApi } from "@/api/linksApi";
import { requirementsApi } from "@/api/requirementsApi";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import { formatDate } from "@/lib/utils";

const tabs = ["Overview", "Description", "Traceability", "Test Coverage", "Comments", "History", "Attachments", "Reviews"];

export function RequirementDetailPage() {
  const { requirementId = "" } = useParams();
  const [tab, setTab] = useState("Overview");
  const requirement = useQuery({
    queryKey: ["requirements", "detail", requirementId],
    queryFn: () => requirementsApi.detail(requirementId),
    enabled: Boolean(requirementId),
  });
  const history = useQuery({
    queryKey: ["requirements", "history", requirementId],
    queryFn: () => requirementsApi.history(requirementId),
    enabled: Boolean(requirementId),
  });
  const links = useQuery({
    queryKey: ["links", requirementId],
    queryFn: () => linksApi.list(requirementId),
    enabled: Boolean(requirementId),
  });

  if (requirement.isLoading) return <LoadingState label="Loading requirement" />;
  if (!requirement.data) return <p className="text-sm text-destructive">Requirement not found.</p>;

  return (
    <>
      <PageHeader
        title={requirement.data.requirementCode}
        description={requirement.data.title}
        actions={
          <Link className="inline-flex h-9 items-center justify-center gap-2 rounded-md border bg-background px-3 text-sm font-medium hover:bg-muted" to="/projects">
            <ArrowLeft className="h-4 w-4" />
            Projects
          </Link>
        }
      />

      <div className="mb-4 flex flex-wrap gap-2 border-b">
        {tabs.map((item) => (
          <button
            key={item}
            className={`border-b-2 px-3 py-2 text-sm font-medium ${tab === item ? "border-primary text-primary" : "border-transparent text-muted-foreground"}`}
            onClick={() => setTab(item)}
          >
            {item}
          </button>
        ))}
      </div>

      {tab === "Overview" ? (
        <div className="grid gap-4 lg:grid-cols-3">
          <Card className="lg:col-span-2">
            <CardHeader>
              <CardTitle>Controlled Fields</CardTitle>
            </CardHeader>
            <CardContent className="grid gap-3 sm:grid-cols-2">
              <Field label="Type" value={requirement.data.type} />
              <Field label="Status" value={<Badge tone={requirement.data.status}>{requirement.data.status}</Badge>} />
              <Field label="Priority" value={<Badge tone={requirement.data.priority}>{requirement.data.priority}</Badge>} />
              <Field label="Criticality" value={requirement.data.criticality ?? "-"} />
              <Field label="Verification" value={requirement.data.verificationMethod ?? "-"} />
              <Field label="Owner" value={requirement.data.ownerName ?? "-"} />
              <Field label="Author" value={requirement.data.authorName ?? "-"} />
              <Field label="Version" value={`v${requirement.data.version}`} />
              <Field label="Created" value={formatDate(requirement.data.createdAt)} />
              <Field label="Modified" value={formatDate(requirement.data.updatedAt)} />
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Coverage</CardTitle>
            </CardHeader>
            <CardContent className="space-y-3">
              <Field label="Trace Links" value={requirement.data.linkCount} />
              <Field label="Linked Test Cases" value={requirement.data.testCaseCount} />
              <Button className="w-full" variant="outline">
                <GitBranch className="h-4 w-4" />
                Impact Analysis
              </Button>
            </CardContent>
          </Card>
        </div>
      ) : null}

      {tab === "Description" ? (
        <Card>
          <CardContent className="space-y-5">
            <section>
              <h2 className="font-semibold">Description</h2>
              <p className="mt-2 text-sm leading-6 text-muted-foreground">{requirement.data.description}</p>
            </section>
            <section>
              <h2 className="font-semibold">Rationale</h2>
              <p className="mt-2 text-sm leading-6 text-muted-foreground">{requirement.data.rationale ?? "-"}</p>
            </section>
            <section>
              <h2 className="font-semibold">Source</h2>
              <p className="mt-2 text-sm leading-6 text-muted-foreground">{requirement.data.source ?? "-"}</p>
            </section>
          </CardContent>
        </Card>
      ) : null}

      {tab === "Traceability" ? (
        <Card>
          <CardContent className="p-0">
            <Table>
              <THead>
                <TR>
                  <TH>Source</TH>
                  <TH>Type</TH>
                  <TH>Target</TH>
                  <TH>Status</TH>
                </TR>
              </THead>
              <TBody>
                {links.data?.map((link) => (
                  <TR key={link.id}>
                    <TD>{link.sourceRequirementCode}</TD>
                    <TD>{link.linkType}</TD>
                    <TD>{link.targetRequirementCode}</TD>
                    <TD>
                      <Badge tone={link.status}>{link.status}</Badge>
                    </TD>
                  </TR>
                ))}
              </TBody>
            </Table>
          </CardContent>
        </Card>
      ) : null}

      {tab === "History" ? (
        <Card>
          <CardContent className="p-0">
            <Table>
              <THead>
                <TR>
                  <TH>Version</TH>
                  <TH>Reason</TH>
                  <TH>Changed By</TH>
                  <TH>Date</TH>
                </TR>
              </THead>
              <TBody>
                {history.data?.map((item) => (
                  <TR key={item.id}>
                    <TD>v{item.version}</TD>
                    <TD>{item.changeReason ?? "-"}</TD>
                    <TD>{item.changedByName ?? "-"}</TD>
                    <TD>{formatDate(item.changedAt)}</TD>
                  </TR>
                ))}
              </TBody>
            </Table>
          </CardContent>
        </Card>
      ) : null}

      {["Test Coverage", "Comments", "Attachments", "Reviews"].includes(tab) ? (
        <Card>
          <CardContent className="p-8 text-sm text-muted-foreground">This workspace tab is ready for the next workflow increment.</CardContent>
        </Card>
      ) : null}
    </>
  );
}

function Field({ label, value }: { label: string; value: ReactNode }) {
  return (
    <div className="rounded-md border bg-muted/20 p-3">
      <div className="text-xs text-muted-foreground">{label}</div>
      <div className="mt-1 font-medium">{value}</div>
    </div>
  );
}
