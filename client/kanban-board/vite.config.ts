import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
    const env = loadEnv(mode, process.cwd(), '')

    return {
        server: { // Thank you, Rachel!
            host: '0.0.0.0',
            port: 5173,
            proxy: {
                "/api": env.VITE_API_PROXY_TARGET || "http://localhost:5275"
            }
        },
        plugins: [react()],
    }
})
