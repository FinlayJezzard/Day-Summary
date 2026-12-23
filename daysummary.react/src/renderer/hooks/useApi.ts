import { useState, useCallback } from "react";
import apiClient from "../utils/api/client";

export function useApi() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const request = useCallback(
    async (
      method: "GET" | "POST" | "PUT" | "DELETE" | "PATCH" | "QUERY",
      url: string,
      data: any,
    ) => {
      setLoading(true);
      setError(null);
      try {
        const res = await apiClient({ method, url, data });
        return res.data;
      } catch (err: any) {
        setError(err.response?.data?.message || err.message);
        throw err;
      } finally {
        setLoading(false);
      }
    },
    [],
  );

  return { request, loading, error };
}
