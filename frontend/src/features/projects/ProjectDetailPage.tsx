import { useMutation, useQuery } from "@tanstack/react-query";
import { ExternalLink, Plus } from "lucide-react";
import { useMemo, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { modulesApi, type ModulePayload } from "@/api/modulesApi";
import { projectsApi } from "@/api/projectsApi";
import { queryClient } from "@/app/queryClient";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import { Textarea } from "@/components/ui/textarea";
import type { ProjectStatus } from "@/types/api";

const moduleStatuses: ProjectStatus[] = ["Planning", "Active", "OnHold", "Completed", "Archived"];

export function ProjectDetailPage() {
  const { projectId = "" } = useParams();
  const [tab, setTab] = useState("Modules");
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState<ModulePayload>({
    projectId,
    name: "",
    prefix: "",
    description: "",
    numberingFormat: "{PREFIX}-REQ-{000}",
    status: "Active",
    ownerId: null,
  });

  const project = useQuery({ queryKey: ["projects", projectId], queryFn: () => projectsApi.detail(projectId), enabled: Boolean(projectId) });
  const modules = useQuery({ queryKey: ["modules", projectId], queryFn: () => modulesApi.list(projectId), enabled: Boolean(projectId) });

  const createModule = useMutation({
    mutationFn: () => modulesApi.create({ ...form, projectId }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["modules", projectId] });
      queryClient.invalidateQueries({ queryKey: ["projects", projectId] });
      setModalOpen(false);
      setForm({ ...form, name: "", prefix: "", description: "" });
    },
  });

  const tabs = useMemo(() => ["Overview", "Modules", "Requirements", "Traceability", "Baselines", "Members"], []);

  if (project.isLoading || modules.isLoading) return <LoadingState label="Loading project" />;
  if (!project.data) return <p className="text-sm text-destructive">Project not found.</p>;

  return (
    <>
      <PageHeader
        title={`${project.data.code} - ${project.data.name}`}
        description={project.data.description ?? undefined}
        actions={
          <Button onClick={() => setModalOpen(true)}>
            <Plus className="h-4 w-4" />
            Module
          </Button>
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
          <Card>
            <CardHeader>
              <CardTitle>Project Status</CardTitle>
            </CardHeader>
            <CardContent className="space-y-3">
              <div className="flex justify-between text-sm">
                <span className="text-muted-foreground">Status</span>
                <Badge tone={project.data.status}>{project.data.status}</Badge>
              </div>
              <div className="flex justify-between text-sm">
                <span className="text-muted-foreground">Owner</span>
                <span>{project.data.ownerName ?? "-"}</span>
              </div>
              <div className="flex justify-between text-sm">
                <span className="text-muted-foreground">Customer</span>
                <span>{project.data.customer ?? "-"}</span>
              </div>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Scope</CardTitle>
            </CardHeader>
            <CardContent className="grid grid-cols-2 gap-4">
              <div>
                <div className="text-3xl font-semibold">{project.data.moduleCount}</div>
                <div className="text-sm text-muted-foreground">Modules</div>
              </div>
              <div>
                <div className="text-3xl font-semibold">{project.data.requirementCount}</div>
                <div className="text-sm text-muted-foreground">Requirements</div>
              </div>
            </CardContent>
          </Card>
        </div>
      ) : null}

      {["Modules", "Requirements"].includes(tab) ? (
        <div className="overflow-hidden rounded-lg border bg-card">
          <Table>
            <THead>
              <TR>
                <TH>Prefix</TH>
                <TH>Module</TH>
                <TH>Status</TH>
                <TH>Requirements</TH>
                <TH>Owner</TH>
                <TH className="w-24">Open</TH>
              </TR>
            </THead>
            <TBody>
              {modules.data?.map((module) => (
                <TR key={module.id}>
                  <TD className="font-mono text-xs font-semibold">{module.prefix}</TD>
                  <TD>
                    <div className="font-medium">{module.name}</div>
                    <div className="max-w-2xl truncate text-xs text-muted-foreground">{module.description}</div>
                  </TD>
                  <TD>
                    <Badge tone={module.status}>{module.status}</Badge>
                  </TD>
                  <TD>{module.requirementCount}</TD>
                  <TD>{module.ownerName ?? "-"}</TD>
                  <TD>
                    <Link
                      className="inline-flex h-9 w-9 items-center justify-center rounded-md hover:bg-muted"
                      to={`/projects/${projectId}/modules/${module.id}`}
                    >
                      <ExternalLink className="h-4 w-4" />
                    </Link>
                  </TD>
                </TR>
              ))}
            </TBody>
          </Table>
        </div>
      ) : null}

      {["Traceability", "Baselines", "Members"].includes(tab) ? (
        <Card>
          <CardContent className="p-8 text-sm text-muted-foreground">
            This tab is represented in the dedicated workspace pages and is ready for deeper project-scoped filtering.
          </CardContent>
        </Card>
      ) : null}

      <Modal open={modalOpen} title="Create Module" onClose={() => setModalOpen(false)}>
        <form
          className="grid gap-4"
          onSubmit={(event) => {
            event.preventDefault();
            createModule.mutate();
          }}
        >
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label>Prefix</Label>
              <Input required value={form.prefix} onChange={(event) => setForm({ ...form, prefix: event.target.value })} />
            </div>
            <div className="space-y-2">
              <Label>Status</Label>
              <Select value={form.status} onChange={(event) => setForm({ ...form, status: event.target.value as ProjectStatus })}>
                {moduleStatuses.map((status) => (
                  <option key={status}>{status}</option>
                ))}
              </Select>
            </div>
          </div>
          <div className="space-y-2">
            <Label>Name</Label>
            <Input required value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} />
          </div>
          <div className="space-y-2">
            <Label>Description</Label>
            <Textarea value={form.description ?? ""} onChange={(event) => setForm({ ...form, description: event.target.value })} />
          </div>
          {createModule.error ? <p className="text-sm text-destructive">{createModule.error.message}</p> : null}
          <div className="flex justify-end gap-2">
            <Button type="button" variant="outline" onClick={() => setModalOpen(false)}>
              Cancel
            </Button>
            <Button disabled={createModule.isPending}>{createModule.isPending ? "Saving" : "Save"}</Button>
          </div>
        </form>
      </Modal>
    </>
  );
}
