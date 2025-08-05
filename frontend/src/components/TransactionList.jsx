import React, { useContext } from 'react';
import { FinanceContext } from '../main.jsx';

export default function TransactionList() {
  const { recent } = useContext(FinanceContext);

  return (
    <div className="p-4 bg-white rounded-2xl shadow overflow-auto">
      <h2 className="text-lg font-medium mb-2">Recent Transactions</h2>
      <div className="overflow-x-auto">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b">
              <th className="text-left py-2">Date</th>
              <th className="text-left py-2">Description</th>
              <th className="text-left py-2">Amount</th>
              <th className="text-left py-2">Category</th>
              <th className="text-left py-2">Anomaly</th>
            </tr>
          </thead>
          <tbody>
            {recent.map(t => (
              <tr key={t.id} className="hover:bg-gray-50">
                <td>{new Date(t.timestamp).toLocaleDateString()}</td>
                <td>{t.description}</td>
                <td className={t.amount < 0 ? 'text-red-600' : 'text-green-600'}>
                  {t.amount.toFixed(2)}
                </td>
                <td>{t.category}</td>
                <td>
                  {t.isAnomaly ? (
                    <span className="text-xs px-2 py-1 bg-yellow-200 rounded">
                      {t.anomalyReason}
                    </span>
                  ) : (
                    <span className="text-xs text-gray-500">normal</span>
                  )}
                </td>
              </tr>
            ))}
            {recent.length === 0 && (
              <tr>
                <td colSpan={5} className="text-center py-4 text-gray-400">
                  No transactions yet.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
