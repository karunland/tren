import { useEffect, useRef, useState } from "react";
import * as signalR from "@microsoft/signalr";
import { API_URL, getAccessToken } from "../api";

function getTime() {
  return new Date().toLocaleTimeString("tr-TR", { hour12: false });
}

export default function AdminPanel() {
  const [gpsLogs, setGpsLogs] = useState([]);
  const [railLogs, setRailLogs] = useState([]);
  const [status, setStatus] = useState("Bağlanıyor...");

  const gpsBottomRef = useRef(null);
  const railBottomRef = useRef(null);

  useEffect(() => {
    gpsBottomRef.current?.scrollIntoView();
  }, [gpsLogs]);

  useEffect(() => {
    railBottomRef.current?.scrollIntoView();
  }, [railLogs]);

  useEffect(() => {
    let cancelled = false;

    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${API_URL}/hubs/dashboard`, {
        accessTokenFactory: () => getAccessToken() || "",
      })
      .withAutomaticReconnect()
      .build();

    connection.on("GpsUpdated", (data) => {
      const km = data.chainageM ? (data.chainageM / 1000).toFixed(2) : "0.00";
      const loc = data.locationText || `${data.lat}, ${data.lon}`;
      const flags = `${data.inTunnel ? " [TÜNEL]" : ""}${data.isOutlier ? " [OUTLIER]" : ""}`;

      setGpsLogs((prev) => [
        ...prev.slice(-199),
        {
          id: Date.now() + Math.random(),
          time: getTime(),
          text: `#${data.msgId} | ${loc} | km=${km} | ${data.route || ""}${flags}`,
        },
      ]);
    });

    connection.on("TelemetryUpdated", (data) => {
      setRailLogs((prev) => [
        ...prev.slice(-199),
        {
          id: Date.now() + Math.random(),
          time: getTime(),
          text: `#${data.msgId} | sess=${data.sessionId} seq=${data.sequence} | rmsZ=${data.rmsZ} peakZ=${data.peakRawZ}`,
        },
      ]);
    });

    connection.onreconnecting(() => setStatus("Yeniden bağlanıyor..."));
    connection.onreconnected(() => setStatus("Bağlı"));
    connection.onclose(() => setStatus("Bağlantı kesildi"));

    connection
      .start()
      .then(() => {
        if (!cancelled) setStatus("Bağlı");
      })
      .catch(() => {
        if (!cancelled) setStatus("Bağlantı yok");
      });

    return () => {
      cancelled = true;
      connection.stop();
    };
  }, []);

  return (
    <div className="grid h-full w-full grid-rows-2">
      {/* Üst yarı: GPS Akışı */}
      <div className="flex min-h-0 flex-col border-b border-gray-300">
        <div className="min-h-0 flex-1 overflow-y-auto bg-gray-950 p-2 font-mono text-xs text-green-300">
          {gpsLogs.length === 0 ? (
            <div className="text-gray-500">GPS verisi bekleniyor...</div>
          ) : (
            gpsLogs.map((log) => (
              <div key={log.id} className="leading-5">
                <span className="text-gray-500">[{log.time}]</span> {log.text}
              </div>
            ))
          )}
          <div ref={gpsBottomRef} />
        </div>
      </div>

      {/* Alt yarı: Rail / Sensör Akışı */}
      <div className="flex min-h-0 flex-col">

        <div className="min-h-0 flex-1 overflow-y-auto bg-gray-950 p-2 font-mono text-xs text-sky-300">
          {railLogs.length === 0 ? (
            <div className="text-gray-500">Sensör verisi bekleniyor...</div>
          ) : (
            railLogs.map((log) => (
              <div key={log.id} className="leading-5">
                <span className="text-gray-500">[{log.time}]</span> {log.text}
              </div>
            ))
          )}
          <div ref={railBottomRef} />
        </div>
      </div>
    </div>
  );
}
