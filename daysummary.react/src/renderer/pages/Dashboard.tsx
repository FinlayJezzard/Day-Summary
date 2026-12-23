import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/authContext";

export function Dashboard() {
  const navigate = useNavigate();
  const { logout } = useAuth();

  function handleLogout() {
    logout();
    navigate("/login", { replace: true });
  }

  return (
    <div style={{ padding: 40, fontFamily: "Inter, sans-serif" }}>
      <h1>Dashboard</h1>
      <p>You're seeing this because a valid token was found in localStorage.</p>
      <button onClick={handleLogout}>Log out</button>
    </div>
  );
}
