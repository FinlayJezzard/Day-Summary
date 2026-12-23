import { createContext, useContext, useEffect, useState } from "react";
import api from "../utils/api/client";

type AuthContextType = {
  user: any;
  loading: boolean;
  requestOtp: (identifier: { email: string; phone: string }) => Promise<void>;
  verifyOtp: (
    identifier: { email: string; phone: string },
    code: string,
  ) => Promise<void>;
  logout: () => Promise<void>;
};

const AuthContext = createContext<AuthContextType | null>(null);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<any>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api
      .post("/auth/refresh")
      .then((res) => setUser(res.data.user))
      .catch(() => setUser(null))
      .finally(() => setLoading(false));
  }, []);

  const requestOtp = async (identifier: { email: string; phone: string }) => {
    await api.post("/auth/otp/request", { ...identifier });
    // no user/token yet — just confirms a code was sent
  };

  const verifyOtp = async (
    identifier: { email: string; phone: string },
    code: string,
  ) => {
    const res = await api.post("/auth/otp/verify", { ...identifier, code });
    setUser(res.data.user); // this is the actual "login" moment
  };

  const logout = async () => {
    await api.post("/auth/logout");
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{ user, loading, requestOtp, verifyOtp, logout }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export const useAuth = () => {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth must be used within an AuthProvider");
  }

  return context;
};
