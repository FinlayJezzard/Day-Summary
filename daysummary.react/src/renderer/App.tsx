import "./App.css";
import { BrowserRouter, Routes, Route } from "react-router-dom";
import {
  Dashboard,
  Login,
  Projects,
  Reports,
  Settings,
  TimeTracker,
} from "./pages/index";
import { ProtectedRoute } from "./components/ProtectedRoute";
import Budget from "./pages/Budget";
import Expenses from "./pages/Expenses";
import { AuthProvider } from "./context/authContext";

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<Login />} />

          {/* Add every route that needs a token inside ProtectedRoute */}
          <Route
            path="/"
            element={
              <ProtectedRoute>
                <Dashboard />
              </ProtectedRoute>
            }
          />
          <Route
            path="/Budget"
            element={
              <ProtectedRoute>
                <Budget />
              </ProtectedRoute>
            }
          />
          <Route
            path="/Expenses"
            element={
              <ProtectedRoute>
                <Expenses />
              </ProtectedRoute>
            }
          />
          <Route
            path="/TimeTracker"
            element={
              <ProtectedRoute>
                <TimeTracker />
              </ProtectedRoute>
            }
          />
          <Route
            path="/Projects"
            element={
              <ProtectedRoute>
                <Projects />
              </ProtectedRoute>
            }
          />
          <Route
            path="/Settings"
            element={
              <ProtectedRoute>
                <Settings />
              </ProtectedRoute>
            }
          />
          <Route
            path="/Reports"
            element={
              <ProtectedRoute>
                <Reports />
              </ProtectedRoute>
            }
          />

          {/* Example of a second protected route */}
          {/*
        <Route
          path="/settings"
          element={
            <ProtectedRoute>
              <Settings />
            </ProtectedRoute>
          }
        />
        */}
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}
