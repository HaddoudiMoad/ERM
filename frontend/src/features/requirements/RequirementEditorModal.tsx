import { useEffect, useState } from "react";
import type { RequirementPayload } from "@/api/requirementsApi";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import {
  requirementPriorities,
  requirementStatuses,
  requirementTypes,
  verificationMethods,
} from "@/features/requirements/requirementOptions";
import type { RequirementResponse } from "@/types/api";

interface RequirementEditorModalProps {
  open: boolean;
  moduleId: string;
  parentId?: string | null;
  requirement?: RequirementResponse | null;
  isSaving?: boolean;
  error?: Error | null;
  onClose: () => void;
  onSubmit: (payload: RequirementPayload & { moduleId: string }) => void;
}

export function RequirementEditorModal({
  open,
  moduleId,
  parentId,
  requirement,
  isSaving,
  error,
  onClose,
  onSubmit,
}: RequirementEditorModalProps) {
  const [form, setForm] = useState<RequirementPayload & { moduleId: string }>({
    moduleId,
    parentId: parentId ?? null,
    title: "",
    description: "",
    type: "System",
    status: "Draft",
    priority: "Medium",
    criticality: "",
    verificationMethod: "Test",
    rationale: "",
    source: "",
    ownerId: null,
    orderIndex: 1,
    changeReason: "",
  });

  useEffect(() => {
    if (!open) return;
    setForm(
      requirement
        ? {
            moduleId,
            parentId: requirement.parentId ?? null,
            title: requirement.title,
            description: requirement.description,
            type: requirement.type,
            status: requirement.status,
            priority: requirement.priority,
            criticality: requirement.criticality ?? "",
            verificationMethod: requirement.verificationMethod ?? "Test",
            rationale: requirement.rationale ?? "",
            source: requirement.source ?? "",
            ownerId: requirement.ownerId ?? null,
            orderIndex: requirement.orderIndex,
            changeReason: "",
          }
        : {
            moduleId,
            parentId: parentId ?? null,
            title: "",
            description: "",
            type: "System",
            status: "Draft",
            priority: "Medium",
            criticality: "",
            verificationMethod: "Test",
            rationale: "",
            source: "",
            ownerId: null,
            orderIndex: 1,
            changeReason: "",
          },
    );
  }, [open, moduleId, parentId, requirement]);

  return (
    <Modal open={open} title={requirement ? "Edit Requirement" : "Create Requirement"} onClose={onClose}>
      <form
        className="grid gap-4"
        onSubmit={(event) => {
          event.preventDefault();
          onSubmit(form);
        }}
      >
        <div className="space-y-2">
          <Label>Title</Label>
          <Input required value={form.title} onChange={(event) => setForm({ ...form, title: event.target.value })} />
        </div>
        <div className="space-y-2">
          <Label>Description</Label>
          <Textarea required value={form.description} onChange={(event) => setForm({ ...form, description: event.target.value })} />
        </div>
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <div className="space-y-2">
            <Label>Type</Label>
            <Select value={form.type} onChange={(event) => setForm({ ...form, type: event.target.value as typeof form.type })}>
              {requirementTypes.map((type) => (
                <option key={type}>{type}</option>
              ))}
            </Select>
          </div>
          <div className="space-y-2">
            <Label>Priority</Label>
            <Select value={form.priority} onChange={(event) => setForm({ ...form, priority: event.target.value as typeof form.priority })}>
              {requirementPriorities.map((priority) => (
                <option key={priority}>{priority}</option>
              ))}
            </Select>
          </div>
          <div className="space-y-2">
            <Label>Status</Label>
            <Select value={form.status} onChange={(event) => setForm({ ...form, status: event.target.value as typeof form.status })}>
              {requirementStatuses.map((status) => (
                <option key={status}>{status}</option>
              ))}
            </Select>
          </div>
          <div className="space-y-2">
            <Label>Verification</Label>
            <Select
              value={form.verificationMethod ?? ""}
              onChange={(event) => setForm({ ...form, verificationMethod: event.target.value as typeof form.verificationMethod })}
            >
              {verificationMethods.map((method) => (
                <option key={method}>{method}</option>
              ))}
            </Select>
          </div>
        </div>
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="space-y-2">
            <Label>Criticality</Label>
            <Input value={form.criticality ?? ""} onChange={(event) => setForm({ ...form, criticality: event.target.value })} />
          </div>
          <div className="space-y-2">
            <Label>Source</Label>
            <Input value={form.source ?? ""} onChange={(event) => setForm({ ...form, source: event.target.value })} />
          </div>
        </div>
        <div className="space-y-2">
          <Label>Rationale</Label>
          <Textarea value={form.rationale ?? ""} onChange={(event) => setForm({ ...form, rationale: event.target.value })} />
        </div>
        {requirement ? (
          <div className="space-y-2">
            <Label>Change Reason</Label>
            <Input value={form.changeReason ?? ""} onChange={(event) => setForm({ ...form, changeReason: event.target.value })} />
          </div>
        ) : null}
        {error ? <p className="text-sm text-destructive">{error.message}</p> : null}
        <div className="flex justify-end gap-2">
          <Button type="button" variant="outline" onClick={onClose}>
            Cancel
          </Button>
          <Button disabled={isSaving}>{isSaving ? "Saving" : "Save"}</Button>
        </div>
      </form>
    </Modal>
  );
}
