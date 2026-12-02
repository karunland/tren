export const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5080";

const STORAGE_KEY = "raytrace_auth";
let onUnauthorized = null;

export function getSavedAuth() {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY);
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
}

export function getAccessToken() {
  return getSavedAuth()?.accessToken || null;
}

export function setUnauthorizedHandler(handler) {
  onUnauthorized = handler;
}

export async function login(username, password) {
  const res = await fetch(`${API_URL}/api/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ username, password }),
  });

  if (!res.ok) {
    const err = await res.json().catch(() => ({}));
    throw new Error(err.message || "Giriş başarısız.");
  }

  const data = await res.json();
  sessionStorage.setItem(STORAGE_KEY, JSON.stringify(data));
  return data;
}

export function logout() {
  sessionStorage.removeItem(STORAGE_KEY);
}

export async function apiFetch(path, options = {}) {
  const headers = new Headers(options.headers || {});
  const token = getAccessToken();
  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const res = await fetch(`${API_URL}${path}`, {
    ...options,
    headers,
  });

  if (res.status === 401) {
    logout();
    if (onUnauthorized) onUnauthorized();
  }

  return res;
}
