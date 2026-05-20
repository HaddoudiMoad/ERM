import { useQuery } from "@tanstack/react-query";
import { usersApi } from "@/api/usersApi";
import { LoadingState } from "@/components/common/LoadingState";
import { PageHeader } from "@/components/layout/PageHeader";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";

export function SettingsPage() {
  const users = useQuery({ queryKey: ["users"], queryFn: usersApi.list });

  if (users.isLoading) return <LoadingState label="Loading settings" />;

  return (
    <>
      <PageHeader title="Settings" description="User roles, access model, and import/export extension points." />
      <div className="grid gap-4 lg:grid-cols-[1fr_360px]">
        <Card>
          <CardHeader>
            <CardTitle>Users and Roles</CardTitle>
          </CardHeader>
          <CardContent className="p-0">
            <Table>
              <THead>
                <TR>
                  <TH>Name</TH>
                  <TH>Email</TH>
                  <TH>Role</TH>
                </TR>
              </THead>
              <TBody>
                {users.data?.map((user) => (
                  <TR key={user.id}>
                    <TD className="font-medium">{user.fullName}</TD>
                    <TD>{user.email}</TD>
                    <TD>
                      <Badge>{user.role}</Badge>
                    </TD>
                  </TR>
                ))}
              </TBody>
            </Table>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle>Import / Export</CardTitle>
          </CardHeader>
          <CardContent className="space-y-3 text-sm text-muted-foreground">
            <p>CSV, JSON, Excel, PDF, and ReqIF adapters are represented in the architecture and ready for implementation as bounded services.</p>
            <p>Desktop packaging can be added later with Tauri without changing the domain or API contracts.</p>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
