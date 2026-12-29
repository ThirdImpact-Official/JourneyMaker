import { Outlet } from "react-router-dom";
import Sidebar from "../components/sidebar/sidebar";
import { EvaShell } from "../components/evangelion/shell";

const DashboardLayout = () => {
  return (
    <EvaShell theme="original">
      <div className="flex h-screen w-full overflow-hidden bg-(--eu-bg) text-(--eu-ink)">

        {/* Sidebar */}
        <aside className="h-full w-64 shrink-0 border-r border-(--eu-border)">
          <Sidebar />
        </aside>

        {/* Main Content */}
        <main className="min-w-0 flex-1 h-full overflow-y-auto">
          <div className="min-h-full w-full p-6">
            <Outlet />
          </div>
        </main>

      </div>
    </EvaShell>
  );
};

export default DashboardLayout;