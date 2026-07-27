import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  base: "/react-dist/",
  build: {
    outDir: "../wwwroot/react-dist",
    emptyOutDir: true,
    manifest: true,
    rollupOptions: {
      input: "src/main.jsx",
    },
  },
  server: {
    port: 5173,
    strictPort: true,
    cors: true,
  },
});
