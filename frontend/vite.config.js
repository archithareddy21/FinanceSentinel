import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [
    react({
      // turn off the refresh runtime that’s throwing the error
      fastRefresh: false
    })
  ],
  server: { port: 3000 }
});
