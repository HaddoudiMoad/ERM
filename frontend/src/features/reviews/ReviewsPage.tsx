import { useMutation, useQuery } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { useState } from "react";
import { requirementsApi } from "@/api/requirementsApi";
import { reviewsApi } from "@/api/reviewsApi";
import { usersApi } from "@/api/usersApi";
import { queryClient } from "@/app/queryClient";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";
import { formatDate } from "@/lib/utils";

export function ReviewsPage() {
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState({ requirementId: "", reviewerId: "" });
  const reviews = useQuery({ queryKey: ["reviews"], queryFn: reviewsApi.list });
  const requirements = useQuery({ queryKey: ["requirements", "all"], queryFn: () => requirementsApi.list() });
  const users = useQuery({ queryKey: ["users"], queryFn: usersApi.list });

  const createReview = useMutation({
    mutationFn: () => reviewsApi.create(form),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["reviews"] });
      setModalOpen(false);
    },
  });

  const decide = useMutation({
    mutationFn: ({ id, decision }: { id: string; decision: "Approved" | "Rejected" | "NeedsModification" }) =>
      reviewsApi.decide(id, { decision, comment: `Decision: ${decision}` }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["reviews"] }),
  });

  if (reviews.isLoading || requirements.isLoading || users.isLoading) return <LoadingState label="Loading reviews" />;

  return (
    <>
      <PageHeader
        title="Reviews"
        description="Route requirements through formal reviewer decisions and approval status changes."
        actions={
          <Button onClick={() => setModalOpen(true)}>
            <Plus className="h-4 w-4" />
            Review
          </Button>
        }
      />
      <div className="overflow-hidden rounded-lg border bg-card">
        <Table>
          <THead>
            <TR>
              <TH>Requirement</TH>
              <TH>Reviewer</TH>
              <TH>Status</TH>
              <TH>Created</TH>
              <TH className="w-64">Decision</TH>
            </TR>
          </THead>
          <TBody>
            {reviews.data?.map((review) => (
              <TR key={review.id}>
                <TD className="font-mono text-xs font-semibold">{review.requirementCode}</TD>
                <TD>{review.reviewerName}</TD>
                <TD>
                  <Badge tone={review.status}>{review.status}</Badge>
                </TD>
                <TD>{formatDate(review.createdAt)}</TD>
                <TD>
                  <div className="flex flex-wrap gap-2">
                    <Button size="sm" variant="outline" onClick={() => decide.mutate({ id: review.id, decision: "Approved" })}>
                      Approve
                    </Button>
                    <Button size="sm" variant="outline" onClick={() => decide.mutate({ id: review.id, decision: "NeedsModification" })}>
                      Modify
                    </Button>
                    <Button size="sm" variant="outline" onClick={() => decide.mutate({ id: review.id, decision: "Rejected" })}>
                      Reject
                    </Button>
                  </div>
                </TD>
              </TR>
            ))}
          </TBody>
        </Table>
      </div>

      <Modal open={modalOpen} title="Create Review" onClose={() => setModalOpen(false)}>
        <form
          className="grid gap-4"
          onSubmit={(event) => {
            event.preventDefault();
            createReview.mutate();
          }}
        >
          <div className="space-y-2">
            <Label>Requirement</Label>
            <Select required value={form.requirementId} onChange={(event) => setForm({ ...form, requirementId: event.target.value })}>
              <option value="">Select requirement</option>
              {requirements.data?.map((requirement) => (
                <option key={requirement.id} value={requirement.id}>
                  {requirement.requirementCode} - {requirement.title}
                </option>
              ))}
            </Select>
          </div>
          <div className="space-y-2">
            <Label>Reviewer</Label>
            <Select required value={form.reviewerId} onChange={(event) => setForm({ ...form, reviewerId: event.target.value })}>
              <option value="">Select reviewer</option>
              {users.data?.map((user) => (
                <option key={user.id} value={user.id}>
                  {user.fullName} ({user.role})
                </option>
              ))}
            </Select>
          </div>
          {createReview.error ? <p className="text-sm text-destructive">{createReview.error.message}</p> : null}
          <div className="flex justify-end gap-2">
            <Button type="button" variant="outline" onClick={() => setModalOpen(false)}>
              Cancel
            </Button>
            <Button disabled={createReview.isPending}>Create</Button>
          </div>
        </form>
      </Modal>
    </>
  );
}
