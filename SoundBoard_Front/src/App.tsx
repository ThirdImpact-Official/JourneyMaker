import "./App.css";

import { BrowserRouter, Routes, Route } from "react-router-dom";
import { Suspense } from "react";

import { AppRoute,SideBarAppRoute } from "./routes/Route";
import { EvaWaveform } from "./components/evangelion/waveform";
import { EvaShell } from "./components/evangelion/shell";
import DashboardLayout from "./Layout/DashboardLayout";
import Mainlayout from "./Layout/Mainlayout";

function App() {
  return (
    <BrowserRouter>
      <EvaShell theme="original">
        <Suspense
          fallback={
            <div className="flex min-h-screen items-center justify-center bg-zinc-950 p-6">
              <EvaWaveform
                phase={31}
                title="SOUNDBOARD // INITIALIZING"
                subtitle="Loading audio control modules..."
                readout={{
                  label: "SYNC",
                  unit: "%",
                }}
                legend
              />
            </div>
          }
        >
          <Routes>
            <Route element={< Mainlayout/>}>
              {AppRoute.map((route) => (
                <Route
                  key={route.path}
                  path={route.path}
                  element={route.component}
                />
              ))}
            </Route>
            <Route element={<DashboardLayout />}>
              {SideBarAppRoute.map((route) => (
                <Route
                  key={route.path}
                  path={route.path}
                  element={route.component}
                />
              ))}
            </Route>
          </Routes>
        </Suspense>
        
      </EvaShell>
    </BrowserRouter>
  );
}

export default App;