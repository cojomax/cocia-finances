import { fileURLToPath, URL } from "node:url";
import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    // TODO Understand this
    alias: { "@": fileURLToPath(new URL("./src", import.meta.url)) },
  },
  server: {
    proxy: {
      // The SPA only ever calls same-origin /api/*. In dev, Vite hands it to the BFF
      // (Cocia.Bff launchSettings "http" profile), which strips the prefix and proxies
      // to Cocia.Api (ADR-0002/0011). The web app never knows the API's address.
      // Host is kept as the Vite origin (no changeOrigin), so the BFF builds URLs
      // (e.g. OIDC redirect URIs later) for the origin the browser is actually on.
      "/api": {
        target: "http://localhost:5018",
      },
    },
  },
});
