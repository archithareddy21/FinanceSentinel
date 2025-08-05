# FinanceSentinel

## Overview
FinanceSentinel is a C#/.NET 8 personal finance assistant with a React frontend. It forecasts cashflow using exponential smoothing and detects anomalous spending via rolling-window z-score.

## Structure
- backend: ASP.NET Core Web API with forecasting and anomaly detection.
- frontend: React (Vite) dashboard.

## Quickstart

### Backend
```bash
cd backend/FinanceSentinel.API
dotnet restore
dotnet build
dotnet run
```
API runs on http://localhost:5000

### Frontend
```bash
cd frontend
npm install
npm run dev
```

Environment variable: create `.env` with:
VITE_API_BASE=http://localhost:5000/api

## Key Concepts
- Forecasting: exponential smoothing (O(1) per update)
- Anomaly Detection: rolling-window z-score (O(1))
- SQLite for persistence
- React dashboard using recharts

## Next Steps
- Add authentication
- Multi-horizon forecasts
- Export alerts
