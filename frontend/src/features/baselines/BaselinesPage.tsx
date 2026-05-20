import { useMutation, useQuery } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { useState } from "react";
import { baselinesApi } from "@/api/baselinesApi";
import { projectsApi } from "@/api/projectsApi";
import { queryClient } from "@/app/queryClient";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import { Textarea } from "@/components/ui/textarea";
import { formatDate } from "@/lib/utils";

export function BaselinesPage() {
  const [modalOpen, setModalOpen] = useState(false);
  const [selectedBaselineId, setSelectedBaselineId] = useState("");
  const [form, setForm] = useState({ projectId: "", name: "", description: "" });
  const projects = useQuery({ queryKey: ["projects"], queryFn: projectsApi.list });
  const baselines = useQuery({ queryKey: ["baselines"], queryFn: () => baselinesApi.list() });
  const comparison = useQuery({
    queryKey: ["baselines", "compare", selectedBaselineId],
    queryFn: () => baselinesApi.compare(selectedBaselineId),
    enabled: Boolean(selectedBaselineId),
  });

  const createBaseline = useMutation({
    mutationFn: () => baselinesApi.create(form),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["baselines"] });
      setModalOpen(false);
      setForm({ projectId: "", name: "", description: "" });
    },
  });

  if (projects.isLoading || baselines.isLoading) return <LoadingState label="Loading baselines" />;

  return (
    <>
      <PageHeader
        title="Baselines"
        description="Freeze requirement versions and compare current project state against controlled snapshots."
        actions={
          <Button onClick={() => setModalOpen(true)}>
            <Plus className="h-4 w-4" />
            Baseline
          </Button>
        }
      />
      <div className="grid gap-4 lg:grid-cols-[1fr_340px]">
        <Card>
          <CardHeader>
            <CardTitle>Baseline Registry</CardTitle>
          </CardHeader>
          <CardContent className="p-0">
            <Table>
              <THead>
                <TR>
                  <TH>Name</TH>
                  <TH>Project</TH>
                  <TH>Items</TH>
                  <TH>Created</TH>
                </TR>
              </THead>
              <TBody>
                {baselines.data?.map((baseline) => (
                  <TR key={baseline.id} onClick={() => setSelectedBaselineId(baseline.id)} className="cursor-pointer">
                    <TD>
                      <div className="font-medium">{baseline.name}</div>
                      <div className="text-xs text-muted-foreground">{baseline.description}</div>
                    </TD>
                    <TD>{projects.data?.find((project) => project.id === baseline.projectId)?.code ?? "-"}</TD>
                    <TD>{baseline.itemCount}</TD>
                    <TD>{formatDate(baseline.createdAt)}</TD>
                  </TR>
                ))}
              </TBody>
            </Table>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle>Comparison</CardTitle>
          </CardHeader>
          <CardContent>
            {comparison.data ? (
              <div className="grid grid-cols-2 gap-3">
                <Metric label="Added" value={comparison.data.added} />
                <Metric label="Modified" value={comparison.data.modified} />
                <Metric label="Deleted" value={comparison.data.deleted} />
                <Metric label="Status" value={comparison.data.statusChanges} />
              </div>
            ) : (
              <p className="text-sm text-muted-foreground">Select a baseline to compare it with current requirements.</p>
            )}
          </CardContent>
        </Card>
      </div>

      <Modal open={modalOpen} title="Create Baseline" onClose={() => setModalOpen(false)}>
        <form
          className="grid gap-4"
          onSubmit={(event) => {
            event.preventDefault();
            createBaseline.mutate();
          }}
        >
          <div className="space-y-2">
            <Label>Project</Label>
            <Select required value={form.projectId} onChange={(event) => setForm({ ...form, projectId: event.target.value })}>
              <option value="">Select project</option>
              {projects.data?.map((project) => (
                <option key={project.id} value={project.id}>
                  {project.code} - {project.name}
                </option>
              ))}
            </Select>
          </div>
          <div className="space-y-2">
            <Label>Name</Label>
            <Input required value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} />
          </div>
          <div className="space-y-2">
            <Label>Description</Label>
            <Textarea value={form.description} onChange={(event) => setForm({ ...form, description: event.target.value })} />
          </div>
          {createBaseline.error ? <p className="text-sm text-destructive">{createBaseline.error.message}</p> : null}
          <div className="flex justify-end gap-2">
            <Button type="button" variant="outline" onClick={() => setModalOpen(false)}>
              Cancel
            </Button>
            <Button disabled={createBaseline.isPending}>Create</Button>
          </div>
        </form>
      </Modal>
    </>
  );
}

function Metric({ label, value }: { label: string; value: number }) {
  return (
    <div className="rounded-md border bg-muted/20 p-4">
      <div className="text-2xl font-semibold">{value}</div>
      <div className="text-sm text-muted-foreground">{label}</div>
    </div>
  );
}
