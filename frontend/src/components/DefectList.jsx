import { useEffect, useState } from "react";
import * as signalR from "@microsoft/signalr";
import { API_URL, apiFetch, getAccessToken } from "../api";

function getDefectLevel(confidence) {
  if (confidence >= 1.0) return "Yüksek";
  if (confidence >= 0.66) return "Orta";
  return "Düşük";
}

export default function DefectList({ selectedId, onSelect }) {
  const [defects, setDefects] = useState([]);

  useEffect(() => {
    async function loadDefects() {
      const res = await apiFetch("/api/defects/getAll");
      if (res.ok) {
        const data = await res.json();
        setDefects(data);
      }
    }

    loadDefects();

    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${API_URL}/hubs/dashboard`, {
        accessTokenFactory: () => getAccessToken() || "",
      })
      .withAutomaticReconnect()
      .build();

    connection.on("DefectUpdated", (defect) => {
      setDefects((prev) => {
        const exists = prev.some((d) => d.id === defect.id);
        const updated = exists
          ? prev.map((d) => (d.id === defect.id ? defect : d))
          : [defect, ...prev];

        return [...updated].sort((a, b) => b.passCount - a.passCount);
      });
    });

    connection.start().catch(() => { });

    return () => {
      connection.stop();
    };
  }, []);

  return (
    <div className="flex h-full w-full flex-col bg-neutral-950 text-neutral-100">
      <div className="flex items-center justify-between border-b px-3 py-2">
        <span className="text-xs">{defects.length} kayıt</span>
        <span className="text-xs text-neutral-400">
          2. haritada görmek için aşağıdaki bir satıra tıklayınız
        </span>
      </div>

      <div className="min-h-0 flex-1 overflow-y-auto">
        {defects.length === 0 ? (
          <div className="flex h-full items-center justify-center">
            ...
          </div>
        ) : (
          <table className="w-full text-left text-xs">
            <thead className="sticky top-0 border-b">
              <tr className="bg-white text-black border-b border-neutral-500">
                <th>Id</th>
                <th>Km</th>
                <th>Konum</th>
                <th>Geçiş</th>
                <th>Güven</th>
                <th></th>
              </tr>
            </thead>
            <tbody className=" divide-neutral-800">
              {defects.map((d) => (
                <tr
                  key={d.id}
                  onClick={() => onSelect?.(d)}
                  className={`cursor-pointer ${selectedId === d.id
                    ? "bg-neutral-800"
                    : "hover:bg-neutral-900"
                    }`}
                >
                  <td>
                    #{d.id}
                  </td>
                  <td>
                    {(d.chainageM / 1000).toFixed(2)} km
                  </td>
                  <td>
                    {d.lat.toFixed(5)}, {d.lon.toFixed(5)}
                  </td>
                  <td>
                    {d.passCount}
                  </td>
                  <td>
                    <span className={`rounded px-2 py-0.5`}>
                      {getDefectLevel(d.confidence)}
                    </span>
                  </td>
                  <td>
                    {d.lastSeenUtc}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div >
  );
}
