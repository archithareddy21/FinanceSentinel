import React, { useContext } from 'react';
import ForecastChart from './components/ForecastChart.jsx';
import TransactionList from './components/TransactionList.jsx';
import AlertBanner from './components/AlertBanner.jsx';
import { FinanceContext } from './main.jsx';

export default function App() {
  const { summary, recent, loading, refresh } = useContext(FinanceContext);

  return (
    <div className="space-y-6">
      <header className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
        <div>
          <h1 className="text-4xl font-bold leading-tight">FinanceSentinel</h1>
          <p className="text-sm text-gray-500 mt-1">
            Forecasting & anomaly detection dashboard
          </p>
        </div>
        <div className="flex items-center gap-3">
          <button
            onClick={refresh}
            className="inline-flex items-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white px-4 py-2 rounded-lg shadow"
          >
            {loading ? 'Refreshing...' : 'Refresh'}
          </button>
        </div>
      </header>

      <AlertBanner />

      {loading ? (
        <div className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="h-24 bg-white rounded-2xl shadow animate-pulse" />
            <div className="h-24 bg-white rounded-2xl shadow animate-pulse" />
            <div className="h-24 bg-white rounded-2xl shadow animate-pulse" />
          </div>
          <div className="grid md:grid-cols-2 gap-6">
            <div className="h-72 bg-white rounded-2xl shadow animate-pulse" />
            <div className="h-72 bg-white rounded-2xl shadow animate-pulse" />
          </div>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="bg-white p-5 rounded-2xl shadow flex flex-col">
              <div className="text-xs uppercase text-gray-500">Total Transactions</div>
              <div className="mt-1 text-2xl font-semibold">{summary?.total ?? 0}</div>
            </div>
            <div className="bg-white p-5 rounded-2xl shadow flex flex-col">
              <div className="text-xs uppercase text-gray-500">Anomalies</div>
              <div className="mt-1 text-2xl font-semibold text-yellow-600">
                {summary?.anomalies ?? 0}
              </div>
            </div>
            <div className="bg-white p-5 rounded-2xl shadow flex flex-col">
              <div className="text-xs uppercase text-gray-500">Latest Forecast</div>
              <div className="mt-1 text-2xl font-semibold">
                {summary?.latestForecast != null
                  ? summary.latestForecast.toFixed(2)
                  : 'N/A'}
              </div>
            </div>
          </div>

          <div className="grid md:grid-cols-2 gap-6">
            <ForecastChart />
            <TransactionList />
          </div>
        </>
      )}
    </div>
);
}
