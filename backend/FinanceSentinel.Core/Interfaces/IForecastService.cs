namespace FinanceSentinel.Core.Interfaces
{
    public interface IForecastService
    {
        decimal ComputeNextForecast(decimal latestObservation);
        decimal? CurrentForecast { get; }
    }
}
