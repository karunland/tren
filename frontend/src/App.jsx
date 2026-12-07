import { useState } from "react";
import { getSavedAuth, logout } from "./api";
import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";

export default function App() {
  const [auth, setAuth] = useState(() => {
    const saved = getSavedAuth();
    return saved ? { username: saved.username, role: saved.role } : null;
  });

  function handleLogout() {
    logout();
    setAuth(null);
  }

  if (!auth) {
    return <Login onLogin={setAuth} />;
  }

  return <Dashboard auth={auth} onLogout={handleLogout} />;
}
