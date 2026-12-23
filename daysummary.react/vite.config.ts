import { defineConfig } from "vite";
import plugin from "@vitejs/plugin-react";
import path from "path";

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [plugin()],
  server: {
    port: 53828,
  },
  resolve: {
    tsconfigPaths: true,
    alias: {
      "@shared": path.resolve(import.meta.dirname, "src/shared"),
    },
  },
});
