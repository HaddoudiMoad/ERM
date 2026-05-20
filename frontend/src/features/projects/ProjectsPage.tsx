import { useMutation, useQuery } from "@tanstack/react-query";
import { Edit, ExternalLink, Plus, Trash2 } from "lucide-react";
import { useState } from "react";
import { Link } from "react-router-dom";
import { projectsApi, type ProjectPayload } from "@/api/projectsApi";
import { usersApi } from "@/api/usersApi";
import { queryClient } from "@/app/queryClient";
import { EmptyState } from "@/components/common/EmptyState";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import { Textarea } from "@/components/ui/textarea";
import { formatDate } from "@/lib/utils";
import type { ProjectResponse, ProjectStatus } from "@/types/api";

const statuses: ProjectStatus[] = ["Planning", "Active", "OnHold", "Completed", "Archived"];

const emptyProject: ProjectPayload = {
  code: "",
  name: "",
  description: "",
  customer: "",
  status: "Active",
  ownerId: null,
};

export function ProjectsPage() {
  const [editing, setEditing] = useState<ProjectResponse | null>(null);
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState<ProjectPayload>(emptyProject);
  const projects = useQuery({ queryKey: ["projects"], queryFn: projectsApi.list });
  const users = useQuery({ queryKey: ["users"], queryFn: usersApi.list });

  const saveMutation = useMutation({
    mutationFn: () => (editing ? projectsApi.update(editing.id, form) : projectsApi.create(form)),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["projects"] });
      closeModal();
    },
  });

  const deleteMutation = useMutation({
    mutationFn: projectsApi.remove,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["projects"] }),
  });

  function openCreate() {
    setEditing(null);
    setForm({ ...emptyProject });
    setModalOpen(true);
  }

  function openEdit(project: ProjectResponse) {
    setEditing(project);
    setModalOpen(true);
    setForm({
      code: project.code,
      name: project.name,
      description: project.description,
      customer: project.customer,
      status: project.status,
      ownerId: project.ownerId,
    });
  }

  function closeModal() {
    setEditing(null);
    setModalOpen(false);
    setForm({ ...emptyProject });
  }

  if (projects.isLoading) return <LoadingState label="Loading projects" />;

  return (
    <>
      <PageHeader
        title="Projects"
        description="Manage project containers for requirement specifications, teams, and baselines."
        actions={
          <Button onClick={openCreate}>
            <Plus className="h-4 w-4" />
            Project
          </Button>
        }
      />

      {projects.data?.length ? (
        <div className="overflow-hidden rounded-lg border bg-card">
          <Table>
            <THead>
              <TR>
                <TH>Code</TH>
                <TH>Project</TH>
                <TH>Customer</TH>
                <TH>Status</TH>
                <TH>Owner</TH>
                <TH>Modules</TH>
                <TH>Requirements</TH>
                <TH>Created</TH>
                <TH className="w-32">Actions</TH>
              </TR>
            </THead>
            <TBody>
              {projects.data.map((project) => (
                <TR key={project.id}>
                  <TD className="font-mono text-xs font-semibold">{project.code}</TD>
                  <TD>
                    <div className="font-medium">{project.name}</div>
                    <div className="max-w-xl truncate text-xs text-muted-foreground">{project.description}</div>
                  </TD>
                  <TD>{project.customer ?? "-"}</TD>
                  <TD>
                    <Badge tone={project.status}>{project.status}</Badge>
                  </TD>
                  <TD>{project.ownerName ?? "-"}</TD>
                  <TD>{project.moduleCount}</TD>
                  <TD>{project.requirementCount}</TD>
                  <TD>{formatDate(project.createdAt)}</TD>
                  <TD>
                    <div className="flex gap-1">
                      <Link
                        className="inline-flex h-9 w-9 items-center justify-center rounded-md hover:bg-muted"
                        title="Open"
                        to={`/projects/${project.id}`}
                      >
                        <ExternalLink className="h-4 w-4" />
                      </Link>
                      <Button size="icon" variant="ghost" title="Edit" onClick={() => openEdit(project)}>
                        <Edit className="h-4 w-4" />
                      </Button>
                      <Button size="icon" variant="ghost" title="Delete" onClick={() => deleteMutation.mutate(project.id)}>
                        <Trash2 className="h-4 w-4" />
                      </Button>
                    </div>
                  </TD>
                </TR>
              ))}
            </TBody>
          </Table>
        </div>
      ) : (
        <EmptyState title="No projects yet" description="Create the first engineering project to start organizing modules and requirements." />
      )}

      <Modal open={modalOpen} title={editing ? "Edit Project" : "Create Project"} onClose={closeModal}>
        <form
          className="grid gap-4"
          onSubmit={(event) => {
            event.preventDefault();
            saveMutation.mutate();
          }}
        >
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label>Project Code</Label>
              <Input required value={form.code} onChange={(event) => setForm({ ...form, code: event.target.value })} />
            </div>
            <div className="space-y-2">
              <Label>Status</Label>
              <Select value={form.status} onChange={(event) => setForm({ ...form, status: event.target.value as ProjectStatus })}>
                {statuses.map((status) => (
                  <option key={status}>{status}</option>
                ))}
              </Select>
            </div>
          </div>
          <div className="space-y-2">
            <Label>Project Name</Label>
            <Input required value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} />
          </div>
          <div className="space-y-2">
            <Label>Customer</Label>
            <Input value={form.customer ?? ""} onChange={(event) => setForm({ ...form, customer: event.target.value })} />
          </div>
          <div className="space-y-2">
            <Label>Owner</Label>
            <Select value={form.ownerId ?? ""} onChange={(event) => setForm({ ...form, ownerId: event.target.value || null })}>
              <option value="">Unassigned</option>
              {users.data?.map((user) => (
                <option key={user.id} value={user.id}>
                  {user.fullName}
                </option>
              ))}
            </Select>
          </div>
          <div className="space-y-2">
            <Label>Description</Label>
            <Textarea value={form.description ?? ""} onChange={(event) => setForm({ ...form, description: event.target.value })} />
          </div>
          {saveMutation.error ? <p className="text-sm text-destructive">{saveMutation.error.message}</p> : null}
          <div className="flex justify-end gap-2">
            <Button type="button" variant="outline" onClick={closeModal}>
              Cancel
            </Button>
            <Button disabled={saveMutation.isPending}>{saveMutation.isPending ? "Saving" : "Save"}</Button>
          </div>
        </form>
      </Modal>
    </>
  );
}
