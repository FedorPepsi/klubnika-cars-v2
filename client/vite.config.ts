import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";

const serverAddress = "http://127.0.0.1:8080";

export default defineConfig({
  plugins: [react()],
  server: { proxy: { "/api": serverAddress } },
  test: { environment: "jsdom", setupFiles: "./src/test/setup.ts" },
});
