import tailwindcss from "@tailwindcss/vite";
import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    // запити /api/... переадресовуються на ASP.NET Core бекенд
    proxy: {
      "/api": "http://localhost:5113",
    },
  },
});
