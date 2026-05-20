import { useMutation, useQuery } from "@tanstack/react-query";
import { GitBranch, Plus } from "lucide-react";
import { useState } from "react";
import { linksApi, type LinkPayload } from "@/api/linksApi";
import { projectsApi } from "@/api/projectsApi";
import { requirementsApi } from "@/api/requirementsApi";
import { traceabilityApi } from "@/api/traceabilityApi";
import { queryClient } from "@/app/queryClient";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import type { RequirementLinkStatus, RequirementLinkType } from "@/types/api";

const linkTypes: RequirementLinkType[] = [
  "Derives",
  "Satisfies",
  "Verifies",
  "DependsOn",
  "ConflictsWith",
  "Refines",
  "Implements",
  "Tests",
  "Covers",
  "Duplicates",
];
const linkStatuses: RequirementLinkStatus[] = ["Proposed", "Valid", "Suspect", "Invalid"];

export function TraceabilityPage() {
  const [projectId, setProjectId] = useState("");
  const [impactRequirementId, setImpactRequirementId] = useState("");
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState<LinkPayload>({
    sourceRequirementId: "",
    targetRequirementId: "",
    linkType: "Satisfies",
    status: "Valid",
  });

  const projects = useQuery({ queryKey: ["projects"], queryFn: projectsApi.list });
  const requirements = useQuery({ queryKey: ["requirements", "all"], queryFn: () => requirementsApi.list() });
  const matrix = useQuery({
    queryKey: ["traceability", "matrix", projectId],
    queryFn: () => traceabilityApi.matrix({ projectId: projectId || undefined }),
  });
  const impact = useQuery({
    queryKey: ["traceability", "impact", impactRequirementId],
    queryFn: () => traceabilityApi.impact(impactRequirementId),
    enabled: Boolean(impactRequirementId),
  });

  const createLink = useMutation({
    mutationFn: () => linksApi.create(form),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["traceability"] });
      setModalOpen(false);
    },
  });

  if (matrix.isLoading || projects.isLoading || requirements.isLoading) return <LoadingState label="Loading traceability" />;

  return (
    <>
      <PageHeader
        title="Traceability"
        description="Inspect source-target relationships, validate coverage, and analyze recursive change impact."
        actions={
          <Button onClick={() => setModalOpen(true)}>
            <Plus className="h-4 w-4" />
            Link
          </Button>
        }
      />

      <div className="mb-4 grid gap-4 lg:grid-cols-[1fr_380px]">
        <Card>
          <CardHeader className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <CardTitle>Traceability Matrix</CardTitle>
            <Select className="sm:max-w-xs" value={projectId} onChange={(event) => setProjectId(event.target.value)}>
              <option value="">All projects</option>
              {projects.data?.map((project) => (
                <option key={project.id} value={project.id}>
                  {project.code} - {project.name}
                </option>
              ))}
            </Select>
          </CardHeader>
          <CardContent className="p-0">
            <Table>
              <THead>
                <TR>
                  <TH>Source</TH>
                  <TH>Source Type</TH>
                  <TH>Link Type</TH>
                  <TH>Target</TH>
                  <TH>Target Type</TH>
                  <TH>Status</TH>
                </TR>
              </THead>
              <TBody>
                {matrix.data?.map((row) => (
                  <TR key={row.linkId}>
                    <TD className="font-mono text-xs font-semibold">{row.source}</TD>
                    <TD>{row.sourceType}</TD>
                    <TD>{row.linkType}</TD>
                    <TD className="font-mono text-xs font-semibold">{row.target}</TD>
                    <TD>{row.targetType}</TD>
                    <TD>
                      <Badge tone={row.status}>{row.status}</Badge>
                    </TD>
                  </TR>
                ))}
              </TBody>
            </Table>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Impact Analysis</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Changed Requirement</Label>
              <Select value={impactRequirementId} onChange={(event) => setImpactRequirementId(event.target.value)}>
                <option value="">Select requirement</option>
                {requirements.data?.map((requirement) => (
                  <option key={requirement.id} value={requirement.id}>
                    {requirement.requirementCode} - {requirement.title}
                  </option>
                ))}
              </Select>
            </div>
            {impact.isFetching ? <LoadingState label="Analyzing" /> : null}
            {impact.data ? (
              <div className="space-y-2">
                <div className="flex items-center gap-2 text-sm font-medium">
                  <GitBranch className="h-4 w-4 text-primary" />
                  {impact.data.changedRequirementCode}
                </div>
                {impact.data.impacted.map((node) => (
                  <div key={node.requirementId} className="rounded-md border p-3 text-sm">
                    <div className="flex items-center justify-between">
                      <span className="font-mono text-xs font-semibold">{node.requirementCode}</span>
                      <Badge tone={node.status}>{node.status}</Badge>
                    </div>
                    <div className="mt-1">{node.title}</div>
                    <div className="mt-1 text-xs text-muted-foreground">Depth {node.depth}</div>
                  </div>
                ))}
              </div>
            ) : null}
          </CardContent>
        </Card>
      </div>

      <Modal open={modalOpen} title="Create Traceability Link" onClose={() => setModalOpen(false)}>
        <form
          className="grid gap-4"
          onSubmit={(event) => {
            event.preventDefault();
            createLink.mutate();
          }}
        >
          <div className="space-y-2">
            <Label>Source</Label>
            <Select value={form.sourceRequirementId} onChange={(event) => setForm({ ...form, sourceRequirementId: event.target.value })}>
              <option value="">Select source</option>
              {requirements.data?.map((requirement) => (
                <option key={requirement.id} value={requirement.id}>
                  {requirement.requirementCode} - {requirement.title}
                </option>
              ))}
            </Select>
          </div>
          <div className="space-y-2">
            <Label>Target</Label>
            <Select value={form.targetRequirementId} onChange={(event) => setForm({ ...form, targetRequirementId: event.target.value })}>
              <option value="">Select target</option>
              {requirements.data?.map((requirement) => (
                <option key={requirement.id} value={requirement.id}>
                  {requirement.requirementCode} - {requirement.title}
                </option>
              ))}
            </Select>
          </div>
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label>Link Type</Label>
              <Select value={form.linkType} onChange={(event) => setForm({ ...form, linkType: event.target.value as RequirementLinkType })}>
                {linkTypes.map((type) => (
                  <option key={type}>{type}</option>
                ))}
              </Select>
            </div>
            <div className="space-y-2">
              <Label>Status</Label>
              <Select value={form.status} onChange={(event) => setForm({ ...form, status: event.target.value as RequirementLinkStatus })}>
                {linkStatuses.map((status) => (
                  <option key={status}>{status}</option>
                ))}
              </Select>
            </div>
          </div>
          {createLink.error ? <p className="text-sm text-destructive">{createLink.error.message}</p> : null}
          <div className="flex justify-end gap-2">
            <Button type="button" variant="outline" onClick={() => setModalOpen(false)}>
              Cancel
            </Button>
            <Button disabled={createLink.isPending}>Save</Button>
          </div>
        </form>
      </Modal>
    </>
  );
}
