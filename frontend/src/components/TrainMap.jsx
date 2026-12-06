import { useEffect, useRef, useState } from "react";
import L from "leaflet";
import * as signalR from "@microsoft/signalr";
import "leaflet/dist/leaflet.css";
import { API_URL, apiFetch, getAccessToken } from "../api";

const DEFAULT_CENTER = [40.59, 29.01];

export default function TrainMap() {
  const mapContainerRef = useRef(null);
  const [status, setStatus] = useState("baglaniyor");

  useEffect(() => {
    let cancelled = false;
    let marker = null;
    let connection = null;

    if (!mapContainerRef.current) return;

    const map = L.map(mapContainerRef.current).setView(DEFAULT_CENTER, 11);

    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png").addTo(map);

    // Panel boyutu oturduktan sonra harita boyutunu yenile
    setTimeout(() => map.invalidateSize(), 100);
    const resizeObserver = new ResizeObserver(() => {
      map.invalidateSize();
    });
    resizeObserver.observe(mapContainerRef.current);

    function updateTrainPosition(lat, lon, text) {
      const label = text || `${lat.toFixed(5)}, ${lon.toFixed(5)}`;

      if (!marker) {
        marker = L.circleMarker([lat, lon], {
          color: "#ffffff",
          fillColor: "#dc2626",
        }).addTo(map);
        marker.bindPopup(label);
        map.setView([lat, lon], 14);
      } else {
        marker.setLatLng([lat, lon]);
        marker.setPopupContent(label);
        marker.bringToFront();
        map.panTo([lat, lon]);
      }
    }

    async function init() {
      // Marmaray hattı ve duraklarını çiz
      try {
        const res = await apiFetch("/api/marmaray");
        if (res.ok) {
          const marmaray = await res.json();
          if (marmaray.track?.length) {
            L.polyline(marmaray.track, {
              color: "#1c53caff",
              weight: 3,
            }).addTo(map);

            marmaray.stations?.forEach((station) => {
              L.circleMarker([station.lat, station.lon], {
                radius: 5,
                color: "#1d4ed8",
                weight: 2,
                fillColor: "#ffffff",
                fillOpacity: 1,
              })
                .bindTooltip(station.name)
                .bindPopup(station.name)
                .addTo(map);
            });
          }
        }
      } catch {
      }

      // SignalR ile canlı GPS güncellemelerini dinle
      connection = new signalR.HubConnectionBuilder()
        .withUrl(`${API_URL}/hubs/dashboard`, {
          accessTokenFactory: () => getAccessToken() || "",
        })
        .withAutomaticReconnect()
        .build();

      connection.on("GpsUpdated", (data) => {
        if (data.isOutlier) return;
        updateTrainPosition(data.lat, data.lon, data.locationText);
      });

      connection.onreconnecting(() => setStatus("Yeniden bağlanıyor..."));
      connection.onreconnected(() => setStatus("Bağlı"));
      connection.onclose(() => setStatus("Bağlantı kesildi"));

      try {
        await connection.start();
        if (!cancelled) setStatus("Bağlı");
      } catch {
        if (!cancelled) setStatus("Backend bağlantısı yok");
      }
    }

    init();

    return () => {
      cancelled = true;
      resizeObserver.disconnect();
      if (connection) {
        connection.stop();
      }
      map.remove();
    };
  }, []);

  return (
    <div className="flex h-full w-full flex-col">
      <div ref={mapContainerRef} className="min-h-0 w-full flex-1" />
    </div>
  );
}
