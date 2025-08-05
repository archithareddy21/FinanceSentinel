using FinanceSentinel.Application.Services;
using Xunit;

namespace FinanceSentinel.Tests
{
    public class ForecastServiceTests
    {
        [Fact]
        public void InitialForecast_EqualsFirstObservation()
        {
            // using named argument smoothingFactor
            var svc = new ForecastService(smoothingFactor: 0.5);
            var first = svc.ComputeNextForecast(100m);
            Assert.Equal(100m, first);
            Assert.Equal(100m, svc.CurrentForecast);
        }

        [Fact]
        public void Smoothing_AppliesExponentialFormula()
        {
            var svc = new ForecastService(smoothingFactor: 0.5);
            svc.ComputeNextForecast(100m); // lastForecast = 100
            var second = svc.ComputeNextForecast(80m);
            // expected: 0.5*80 + 0.5*100 = 90
            Assert.Equal(90m, second);
            Assert.Equal(90m, svc.CurrentForecast);
        }
    }
}
