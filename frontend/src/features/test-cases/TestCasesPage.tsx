import { useMutation, useQuery } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { useState } from "react";
import { projectsApi } from "@/api/projectsApi";
import { testCasesApi } from "@/api/testCasesApi";
import { queryClient } from "@/app/queryClient";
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
import type { TestCaseStatus, TestCaseType } from "@/types/api";

const testTypes: TestCaseType[] = ["UnitTest", "IntegrationTest", "SystemTest", "FunctionalTest", "EnvironmentalTest", "ElectricalTest", "SafetyTest"];
const statuses: TestCaseStatus[] = ["Draft", "Ready", "Executed", "Passed", "Failed", "Blocked", "Obsolete"];

export function TestCasesPage() {
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState({
    projectId: "",
    title: "",
    description: "",
    testType: "SystemTest" as TestCaseType,
    testMethod: "",
    expectedResult: "",
    status: "Draft" as TestCaseStatus,
    ownerId: null,
  });
  const projects = useQuery({ queryKey: ["projects"], queryFn: projectsApi.list });
  const testCases = useQuery({ queryKey: ["test-cases"], queryFn: () => testCasesApi.list() });

  const createTestCase = useMutation({
    mutationFn: () => testCasesApi.create(form),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["test-cases"] });
      setModalOpen(false);
    },
  });

  if (projects.isLoading || testCases.isLoading) return <LoadingState label="Loading test cases" />;

  return (
    <>
      <PageHeader
        title="Test Cases"
        description="Track verification assets and link test coverage back to requirements."
        actions={
          <Button onClick={() => setModalOpen(true)}>
            <Plus className="h-4 w-4" />
            Test Case
          </Button>
        }
      />
      <div className="overflow-hidden rounded-lg border bg-card">
        <Table>
          <THead>
            <TR>
              <TH>ID</TH>
              <TH>Title</TH>
              <TH>Type</TH>
              <TH>Status</TH>
              <TH>Coverage</TH>
              <TH>Created</TH>
            </TR>
          </THead>
          <TBody>
            {testCases.data?.map((testCase) => (
              <TR key={testCase.id}>
                <TD className="font-mono text-xs font-semibold">{testCase.testCaseCode}</TD>
                <TD>
                  <div className="font-medium">{testCase.title}</div>
                  <div className="text-xs text-muted-foreground">{testCase.description}</div>
                </TD>
                <TD>{testCase.testType ?? "-"}</TD>
                <TD>
                  <Badge tone={testCase.status}>{testCase.status}</Badge>
                </TD>
                <TD>{testCase.linkedRequirementCount} requirements</TD>
                <TD>{formatDate(testCase.createdAt)}</TD>
              </TR>
            ))}
          </TBody>
        </Table>
      </div>

      <Modal open={modalOpen} title="Create Test Case" onClose={() => setModalOpen(false)}>
        <form
          className="grid gap-4"
          onSubmit={(event) => {
            event.preventDefault();
            createTestCase.mutate();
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
            <Label>Title</Label>
            <Input required value={form.title} onChange={(event) => setForm({ ...form, title: event.target.value })} />
          </div>
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label>Type</Label>
              <Select value={form.testType} onChange={(event) => setForm({ ...form, testType: event.target.value as TestCaseType })}>
                {testTypes.map((type) => (
                  <option key={type}>{type}</option>
                ))}
              </Select>
            </div>
            <div className="space-y-2">
              <Label>Status</Label>
              <Select value={form.status} onChange={(event) => setForm({ ...form, status: event.target.value as TestCaseStatus })}>
                {statuses.map((status) => (
                  <option key={status}>{status}</option>
                ))}
              </Select>
            </div>
          </div>
          <div className="space-y-2">
            <Label>Description</Label>
            <Textarea value={form.description} onChange={(event) => setForm({ ...form, description: event.target.value })} />
          </div>
          <div className="space-y-2">
            <Label>Expected Result</Label>
            <Textarea value={form.expectedResult} onChange={(event) => setForm({ ...form, expectedResult: event.target.value })} />
          </div>
          {createTestCase.error ? <p className="text-sm text-destructive">{createTestCase.error.message}</p> : null}
          <div className="flex justify-end gap-2">
            <Button type="button" variant="outline" onClick={() => setModalOpen(false)}>
              Cancel
            </Button>
            <Button disabled={createTestCase.isPending}>Create</Button>
          </div>
        </form>
      </Modal>
    </>
  );
}
