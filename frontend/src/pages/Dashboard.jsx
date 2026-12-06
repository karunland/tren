import { useState } from "react";
import TrainMap from "../components/TrainMap";
import DefectList from "../components/DefectList";
import DefectMap from "../components/DefectMap";
import AdminPanel from "../components/AdminPanel";

export default function Dashboard({ auth, onLogout }) {
  const isAdmin = auth.role === "Admin";
  const [selectedDefect, setSelectedDefect] = useState(null);

  return (
    <div className="flex h-screen w-screen flex-col bg-white">
      <header className="flex items-center justify-between border-b border-gray-300 bg-gray-900 px-4 py-2 text-white">
        <span className="font-semibold">RayTrace</span>
        <div className="flex items-center gap-3 text-sm">
          <span>{auth.username}</span>
          <span className="rounded bg-gray-700 px-2 py-0.5 text-xs">
            {auth.role}
          </span>
          <button
            onClick={onLogout}
            className="rounded bg-red-600 px-3 py-1 text-xs font-medium hover:bg-red-700"
          >
            Çıkış
          </button>
        </div>
      </header>

      {isAdmin ? (
        <main className="grid min-h-0 flex-1 grid-cols-2 grid-rows-2">
          <section className="overflow-hidden border-r border-b border-gray-300">
            <TrainMap />
          </section>

          <section className="overflow-hidden border-b border-neutral-800">
            <DefectList
              selectedId={selectedDefect?.id}
              onSelect={setSelectedDefect}
            />
          </section>

          <section className="overflow-hidden border-r border-neutral-800">
            <DefectMap defect={selectedDefect} />
          </section>

          <section className="overflow-hidden">
            <AdminPanel />
          </section>
        </main>
      ) : (
        <main className="min-h-0 flex-1 overflow-hidden">
          <TrainMap />
        </main>
      )}
    </div>
  );
}
