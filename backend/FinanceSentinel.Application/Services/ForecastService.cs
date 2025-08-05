using FinanceSentinel.Core.Interfaces;

namespace FinanceSentinel.Application.Services
{
    public class ForecastService : IForecastService
    {
        private readonly double alpha;
        private decimal? lastForecast;

        public ForecastService(double smoothingFactor = 0.25)
        {
            alpha = smoothingFactor;
        }

        public decimal ComputeNextForecast(decimal latestObservation)
        {
            if (lastForecast == null)
                lastForecast = latestObservation;
            else
                lastForecast = (decimal)alpha * latestObservation + (1 - (decimal)alpha) * lastForecast.Value;

            return lastForecast.Value;
        }

        public decimal? CurrentForecast => lastForecast;
    }
}
