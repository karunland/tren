import { useEffect, useState } from "react";
import { getSavedAuth, logout, setUnauthorizedHandler } from "./api";
import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";

export default function App() {
  const [auth, setAuth] = useState(() => {
    const saved = getSavedAuth();
    return saved ? { username: saved.username, role: saved.role } : null;
  });

  useEffect(() => {
    setUnauthorizedHandler(() => {
      setAuth(null);
    });
  }, []);

  function handleLogout() {
    logout();
    setAuth(null);
  }

  if (!auth) {
    return <Login onLogin={setAuth} />;
  }

  return <Dashboard auth={auth} onLogout={handleLogout} />;
}
