import React, { useContext, useMemo } from 'react';
import {
  LineChart,
  Line,
  XAxis,
  YAxis,
  Tooltip,
  CartesianGrid,
  ResponsiveContainer
} from 'recharts';
import { FinanceContext } from '../main.jsx';

export default function ForecastChart() {
  const { recent } = useContext(FinanceContext);

  const data = useMemo(() => {
    const grouped = {};
    recent.forEach(t => {
      const day = new Date(t.timestamp).toISOString().slice(0, 10);
      grouped[day] = (grouped[day] || 0) + t.amount;
    });
    return Object.entries(grouped)
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([day, amt]) => ({ date: day, actual: amt }));
  }, [recent]);

  return (
    <div className="p-4 bg-white rounded-2xl shadow">
      <h2 className="text-xl font-semibold mb-2">Cashflow (recent)</h2>
      <div style={{ width: '100%', height: 220 }}>
        <ResponsiveContainer width="100%" height="100%">
          <LineChart data={data}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="date" />
            <YAxis />
            <Tooltip />
            <Line
              type="monotone"
              dataKey="actual"
              stroke="#6366f1"
              name="Actual"
              strokeWidth={2}
              dot={false}
            />
          </LineChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}
