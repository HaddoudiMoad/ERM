import { useMutation, useQuery } from "@tanstack/react-query";
import { CheckCircle2, ChevronDown, ChevronRight, Edit, Plus, Trash2 } from "lucide-react";
import { type ReactNode, useMemo, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { modulesApi } from "@/api/modulesApi";
import { requirementsApi, type RequirementPayload } from "@/api/requirementsApi";
import { queryClient } from "@/app/queryClient";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import { RequirementEditorModal } from "@/features/requirements/RequirementEditorModal";
import type { RequirementResponse, RequirementTreeNode } from "@/types/api";

export function ModulePage() {
  const { projectId = "", moduleId = "" } = useParams();
  const [search, setSearch] = useState("");
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [expanded, setExpanded] = useState<Set<string>>(new Set());
  const [editor, setEditor] = useState<{ mode: "create" | "edit"; parentId?: string | null; requirement?: RequirementResponse | null } | null>(
    null,
  );

  const module = useQuery({ queryKey: ["modules", "detail", moduleId], queryFn: () => modulesApi.detail(moduleId), enabled: Boolean(moduleId) });
  const requirements = useQuery({
    queryKey: ["requirements", moduleId, search],
    queryFn: () => requirementsApi.list({ moduleId, search }),
    enabled: Boolean(moduleId),
  });
  const tree = useQuery({ queryKey: ["requirements", "tree", moduleId], queryFn: () => requirementsApi.tree(moduleId), enabled: Boolean(moduleId) });

  const selected = useMemo(
    () => requirements.data?.find((requirement) => requirement.id === selectedId) ?? requirements.data?.[0] ?? null,
    [requirements.data, selectedId],
  );

  const saveRequirement = useMutation({
    mutationFn: (payload: RequirementPayload & { moduleId: string }) =>
      editor?.mode === "edit" && editor.requirement
        ? requirementsApi.update(editor.requirement.id, {
            ...payload,
            orderIndex: payload.orderIndex ?? editor.requirement.orderIndex,
          })
        : requirementsApi.create(payload),
    onSuccess: (requirement) => {
      queryClient.invalidateQueries({ queryKey: ["requirements", moduleId] });
      queryClient.invalidateQueries({ queryKey: ["requirements", "tree", moduleId] });
      queryClient.invalidateQueries({ queryKey: ["modules", projectId] });
      setSelectedId(requirement.id);
      setEditor(null);
    },
  });

  const approveRequirement = useMutation({
    mutationFn: (id: string) => requirementsApi.approve(id, "Approved from module workspace."),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["requirements", moduleId] });
      queryClient.invalidateQueries({ queryKey: ["requirements", "tree", moduleId] });
    },
  });

  const deleteRequirement = useMutation({
    mutationFn: requirementsApi.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["requirements", moduleId] });
      queryClient.invalidateQueries({ queryKey: ["requirements", "tree", moduleId] });
      setSelectedId(null);
    },
  });

  if (module.isLoading || requirements.isLoading || tree.isLoading) return <LoadingState label="Loading module" />;
  if (!module.data) return <p className="text-sm text-destructive">Module not found.</p>;

  return (
    <>
      <PageHeader
        title={module.data.name}
        description={`${module.data.prefix} requirement specification`}
        actions={
          <>
            <Link className="inline-flex h-9 items-center justify-center rounded-md border bg-background px-3 text-sm font-medium hover:bg-muted" to={`/projects/${projectId}`}>
              Project
            </Link>
            <Button onClick={() => setEditor({ mode: "create", parentId: null })}>
              <Plus className="h-4 w-4" />
              Requirement
            </Button>
          </>
        }
      />

      <div className="grid min-h-[720px] gap-4 xl:grid-cols-[320px_minmax(0,1fr)_360px]">
        <Card className="min-h-0">
          <CardHeader>
            <CardTitle>Requirement Tree</CardTitle>
          </CardHeader>
          <CardContent className="max-h-[640px] overflow-auto p-3 scrollbar-thin">
            {tree.data?.map((node) => (
              <TreeNode
                key={node.id}
                node={node}
                expanded={expanded}
                selectedId={selected?.id}
                onToggle={(id) =>
                  setExpanded((current) => {
                    const next = new Set(current);
                    next.has(id) ? next.delete(id) : next.add(id);
                    return next;
                  })
                }
                onSelect={setSelectedId}
              />
            ))}
          </CardContent>
        </Card>

        <Card className="min-w-0">
          <CardHeader className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <CardTitle>Requirements</CardTitle>
            <Input className="sm:max-w-xs" placeholder="Filter requirements" value={search} onChange={(event) => setSearch(event.target.value)} />
          </CardHeader>
          <CardContent className="p-0">
            <div className="max-h-[640px] overflow-auto scrollbar-thin">
              <Table>
                <THead>
                  <TR>
                    <TH>ID</TH>
                    <TH>Title</TH>
                    <TH>Type</TH>
                    <TH>Status</TH>
                    <TH>Priority</TH>
                    <TH>Version</TH>
                    <TH className="w-28">Actions</TH>
                  </TR>
                </THead>
                <TBody>
                  {requirements.data?.map((requirement) => (
                    <TR
                      key={requirement.id}
                      className={requirement.id === selected?.id ? "bg-accent/60" : undefined}
                      onClick={() => setSelectedId(requirement.id)}
                    >
                      <TD className="font-mono text-xs font-semibold">{requirement.requirementCode}</TD>
                      <TD>
                        <div className="font-medium">{requirement.title}</div>
                        <div className="line-clamp-1 max-w-xl text-xs text-muted-foreground">{requirement.description}</div>
                      </TD>
                      <TD>{requirement.type}</TD>
                      <TD>
                        <Badge tone={requirement.status}>{requirement.status}</Badge>
                      </TD>
                      <TD>
                        <Badge tone={requirement.priority}>{requirement.priority}</Badge>
                      </TD>
                      <TD>v{requirement.version}</TD>
                      <TD>
                        <div className="flex gap-1">
                          <Button
                            title="Edit"
                            size="icon"
                            variant="ghost"
                            onClick={(event) => {
                              event.stopPropagation();
                              setEditor({ mode: "edit", requirement });
                            }}
                          >
                            <Edit className="h-4 w-4" />
                          </Button>
                          <Button
                            title="Delete"
                            size="icon"
                            variant="ghost"
                            onClick={(event) => {
                              event.stopPropagation();
                              deleteRequirement.mutate(requirement.id);
                            }}
                          >
                            <Trash2 className="h-4 w-4" />
                          </Button>
                        </div>
                      </TD>
                    </TR>
                  ))}
                </TBody>
              </Table>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Selected Requirement</CardTitle>
          </CardHeader>
          <CardContent>
            {selected ? (
              <div className="space-y-5">
                <div>
                  <div className="font-mono text-xs font-semibold text-primary">{selected.requirementCode}</div>
                  <h2 className="mt-1 text-lg font-semibold">{selected.title}</h2>
                  <p className="mt-2 text-sm text-muted-foreground">{selected.description}</p>
                </div>
                <div className="grid grid-cols-2 gap-3 text-sm">
                  <Field label="Status" value={<Badge tone={selected.status}>{selected.status}</Badge>} />
                  <Field label="Priority" value={<Badge tone={selected.priority}>{selected.priority}</Badge>} />
                  <Field label="Type" value={selected.type} />
                  <Field label="Verification" value={selected.verificationMethod ?? "-"} />
                  <Field label="Owner" value={selected.ownerName ?? "-"} />
                  <Field label="Version" value={`v${selected.version}`} />
                  <Field label="Links" value={selected.linkCount} />
                  <Field label="Tests" value={selected.testCaseCount} />
                </div>
                <div className="flex flex-wrap gap-2">
                  <Button variant="outline" onClick={() => setEditor({ mode: "create", parentId: selected.id })}>
                    <Plus className="h-4 w-4" />
                    Child
                  </Button>
                  <Button variant="outline" onClick={() => setEditor({ mode: "edit", requirement: selected })}>
                    <Edit className="h-4 w-4" />
                    Edit
                  </Button>
                  <Button variant="outline" onClick={() => approveRequirement.mutate(selected.id)}>
                    <CheckCircle2 className="h-4 w-4" />
                    Approve
                  </Button>
                  <Link
                    className="inline-flex h-9 items-center justify-center rounded-md bg-secondary px-3 text-sm font-medium text-secondary-foreground hover:bg-secondary/80"
                    to={`/requirements/${selected.id}`}
                  >
                    Details
                  </Link>
                </div>
                {approveRequirement.error ? <p className="text-sm text-destructive">{approveRequirement.error.message}</p> : null}
              </div>
            ) : (
              <p className="text-sm text-muted-foreground">Select a requirement to preview its controlled fields.</p>
            )}
          </CardContent>
        </Card>
      </div>

      <RequirementEditorModal
        open={Boolean(editor)}
        moduleId={moduleId}
        parentId={editor?.parentId}
        requirement={editor?.requirement}
        isSaving={saveRequirement.isPending}
        error={saveRequirement.error}
        onClose={() => setEditor(null)}
        onSubmit={(payload) => saveRequirement.mutate(payload)}
      />
    </>
  );
}

function TreeNode({
  node,
  expanded,
  selectedId,
  onToggle,
  onSelect,
  depth = 0,
}: {
  node: RequirementTreeNode;
  expanded: Set<string>;
  selectedId?: string;
  onToggle: (id: string) => void;
  onSelect: (id: string) => void;
  depth?: number;
}) {
  const isExpanded = expanded.has(node.id) || depth < 1;
  const hasChildren = node.children.length > 0;

  return (
    <div>
      <button
        className={`flex min-h-9 w-full items-center gap-2 rounded-md px-2 text-left text-sm hover:bg-muted ${selectedId === node.id ? "bg-accent text-accent-foreground" : ""}`}
        style={{ paddingLeft: `${depth * 16 + 8}px` }}
        onClick={() => onSelect(node.id)}
      >
        <span
          className="flex h-5 w-5 shrink-0 items-center justify-center"
          onClick={(event) => {
            event.stopPropagation();
            if (hasChildren) onToggle(node.id);
          }}
        >
          {hasChildren ? isExpanded ? <ChevronDown className="h-4 w-4" /> : <ChevronRight className="h-4 w-4" /> : null}
        </span>
        <span className="min-w-0 flex-1 truncate">
          <span className="font-mono text-xs font-semibold">{node.requirementCode}</span>
          <span className="ml-2">{node.title}</span>
        </span>
      </button>
      {hasChildren && isExpanded
        ? node.children.map((child) => (
            <TreeNode
              key={child.id}
              node={child}
              expanded={expanded}
              selectedId={selectedId}
              onToggle={onToggle}
              onSelect={onSelect}
              depth={depth + 1}
            />
          ))
        : null}
    </div>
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
