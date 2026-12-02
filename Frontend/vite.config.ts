import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";

// Frontend zove /api/... na svojoj adresi, a Vite prosledjuje zahteve na WebApi.
// Tako browser vidi isti origin i nije potreban CORS u backendu.
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    proxy: {
      "/api": {
        target: "http://localhost:5287",
        changeOrigin: true,
      },
    },
  },
});
