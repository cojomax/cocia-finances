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
      // Dev stand-in for the BFF (ADR-0002/0011): the SPA calls same-origin /api/*,
      // which is forwarded to Cocia.Api (launchSettings "http" profile) with the prefix stripped.
      // Once the BFF proxies via YARP, point this at the BFF and drop the rewrite.
      "/api": {
        target: "http://localhost:5077",
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, ""),
      },
    },
  },
});
