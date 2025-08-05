import React, { createContext, useState, useEffect } from 'react';
import { createRoot } from 'react-dom/client';
import App from './App.jsx';
import './index.css';
import { getSummary, getRecent } from './services/api.js';

export const FinanceContext = createContext({
  summary: null,
  recent: [],
  loading: true,
  refresh: () => {},
});

const Root = () => {
  const [summary, setSummary] = useState(null);
  const [recent, setRecent] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchAll = async () => {
    setLoading(true);
    try {
      const [sRes, rRes] = await Promise.all([getSummary(), getRecent()]);
      setSummary(sRes.data);
      setRecent(rRes.data);
    } catch (e) {
      console.error('Fetch failed', e);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAll();
    const interval = setInterval(fetchAll, 30000);
    return () => clearInterval(interval);
  }, []);

  return (
    <FinanceContext.Provider value={{ summary, recent, loading, refresh: fetchAll }}>
      <div className="min-h-screen p-6 max-w-6xl mx-auto">
        <App />
      </div>
    </FinanceContext.Provider>
  );
};

createRoot(document.getElementById('root')).render(<Root />);
