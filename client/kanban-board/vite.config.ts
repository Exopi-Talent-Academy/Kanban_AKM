import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
    server: { // Thank you, Rachel!
        port: 5173,
        proxy: {
            "/api": "http://localhost:5275"
        }
    },
  plugins: [react()],
})
