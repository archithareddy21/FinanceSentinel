import axios from 'axios';
const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE || 'http://localhost:5000/api',
  timeout: 5000,
});
export const ingestTransaction = (txn) => api.post('/transactions/ingest', txn);
export const getRecent = () => api.get('/transactions/recent');
export const getSummary = () => api.get('/transactions/summary');
