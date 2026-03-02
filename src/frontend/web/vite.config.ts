import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api/auth': {
        target: 'http://localhost:5234',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api\/auth/, ''),
      },
      '/api/game': {
        target: 'http://localhost:5025',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api\/game/, ''),
      },
    },
  },
})
