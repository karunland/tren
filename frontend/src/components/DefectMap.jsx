import { useEffect, useRef } from "react";
import L from "leaflet";
import "leaflet/dist/leaflet.css";

const DEFAULT_CENTER = [40.99, 29.03];

export default function DefectMap({ defect }) {
  const mapContainerRef = useRef(null);
  const mapRef = useRef(null);
  const markerRef = useRef(null);

  useEffect(() => {
    if (!mapContainerRef.current) return;

    const map = L.map(mapContainerRef.current).setView(DEFAULT_CENTER, 11);
    mapRef.current = map;

    L.tileLayer(
      "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
    ).addTo(map);

    setTimeout(() => map.invalidateSize(), 100);
    const resizeObserver = new ResizeObserver(() => {
      map.invalidateSize();
    });
    resizeObserver.observe(mapContainerRef.current);

    return () => {
      resizeObserver.disconnect();
      map.remove();
      mapRef.current = null;
      markerRef.current = null;
    };
  }, []);

  useEffect(() => {
    const map = mapRef.current;
    if (!map || !defect) return;

    const label = `#${defect.id} — ${(defect.chainageM / 1000).toFixed(2)} km (Geçiş: ${defect.passCount})`;

    if (!markerRef.current) {
      markerRef.current = L.circleMarker([defect.lat, defect.lon], {
        radius: 8,
        color: "#ffffff",
        weight: 2,
        fillColor: "#dc2626",
        fillOpacity: 1,
      }).addTo(map);
    } else {
      markerRef.current.setLatLng([defect.lat, defect.lon]);
    }

    markerRef.current.bindPopup(label).openPopup();
    map.setView([defect.lat, defect.lon], 15);
  }, [defect]);

  return (
    <div className="flex h-full w-full flex-col bg-neutral-950 text-neutral-100">
      <div ref={mapContainerRef} className="min-h-0 w-full flex-1" />
    </div>
  );
}
