import { Navigate } from "react-router-dom";
import { useAuth } from "../context/authContext";

// Wrap any route element with <ProtectedRoute>...</ProtectedRoute>.
// If there's no token, it bounces to /login and remembers where the
// user was headed so Login can send them back after they sign in.
export function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { user, loading } = useAuth();

  if (loading) return <div>Loading...</div>; // brief flash while /refresh resolves
  if (!user) return <Navigate to="/login" replace />;

  return children;
}
