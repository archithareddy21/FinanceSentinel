import React, { useContext } from 'react';
import { FinanceContext } from '../main.jsx';

export default function AlertBanner() {
  const { summary } = useContext(FinanceContext);
  if (!summary) return null;

  return (
    <div className="bg-yellow-100 border border-yellow-300 text-yellow-800 p-3 rounded mb-4">
      <div className="flex justify-between">
        <div>
          <strong>{summary.anomalies}</strong> anomalies detected. Latest forecast:{' '}
          {summary.latestForecast != null ? summary.latestForecast.toFixed(2) : 'N/A'}
        </div>
      </div>
    </div>
  );
}
