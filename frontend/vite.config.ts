import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";

// Backend API base
const BACKEND_URL = process.env.BACKEND_URL || "http://localhost:5056";

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    proxy: {
      "/api": {
        target: BACKEND_URL,
        changeOrigin: true,
        secure: false,
      },
    },
  },
});
