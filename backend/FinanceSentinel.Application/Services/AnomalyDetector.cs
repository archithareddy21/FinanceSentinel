using System;
using System.Collections.Generic;
using FinanceSentinel.Core.Entities;
using FinanceSentinel.Core.Interfaces;

namespace FinanceSentinel.Application.Services
{
    public class AnomalyDetector : IAnomalyDetector
    {
        private readonly int windowSize;
        private readonly double zThreshold;
        private readonly Queue<decimal> window = new();
        private decimal sum = 0;
        private decimal sumSq = 0;

        public AnomalyDetector(int windowSize, double zThreshold)
        {
            this.windowSize = windowSize;
            this.zThreshold = zThreshold;
        }

        public bool IsAnomalous(Transaction t, out string reason)
        {
            reason = string.Empty;
            decimal amount = t.Amount;

            // Only detect anomalies when we have a full history window
            if (window.Count == windowSize)
            {
                // Compute mean & variance over the current window
                double mean = (double)sum / windowSize;
                double variance = ((double)sumSq / windowSize) - (mean * mean);
                double stdDev = Math.Sqrt(variance);

                // 1) Zero‐variance check: if all previous were identical but this one differs
                if (stdDev == 0 && amount != (decimal)mean)
                {
                    reason = $"Value anomaly: all previous = {mean:F2}, got {amount:F2}";
                    return true;
                }

                // 2) Z‐score check
                if (stdDev > 0)
                {
                    double zScore = Math.Abs((double)amount - mean) / stdDev;
                    if (zScore > zThreshold)
                    {
                        reason = $"Z-score anomaly: z={zScore:F2} > {zThreshold}";
                        return true;
                    }
                }
            }

            // Slide the window: remove oldest if full
            if (window.Count >= windowSize)
            {
                var oldest = window.Dequeue();
                sum -= oldest;
                sumSq -= oldest * oldest;
            }

            // Enqueue the new value for future detection
            window.Enqueue(amount);
            sum += amount;
            sumSq += amount * amount;

            return false;
        }
    }
}

