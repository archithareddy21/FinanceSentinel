using FinanceSentinel.Core.Entities;
using FinanceSentinel.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceSentinel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _repo;
        private readonly IForecastService _forecast;
        private readonly IAnomalyDetector _anomaly;

        public TransactionsController(ITransactionRepository repo, IForecastService forecast, IAnomalyDetector anomaly)
        {
            _repo = repo;
            _forecast = forecast;
            _anomaly = anomaly;
        }

        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest([FromBody] Transaction dto)
        {
            bool isAnomaly = _anomaly.IsAnomalous(dto, out string reason);
            dto.IsAnomaly = isAnomaly;
            dto.AnomalyReason = isAnomaly ? reason : null;

            _forecast.ComputeNextForecast(dto.Amount);
            await _repo.AddAsync(dto);
            return Ok(new { dto.Id, dto.IsAnomaly, dto.AnomalyReason, forecast = _forecast.CurrentForecast });
        }

        [HttpGet("recent")]
        public async Task<IActionResult> Recent() => Ok(await _repo.GetRecentAsync(30));

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            var all = (await _repo.GetAllAsync()).ToList();
            var anomalies = all.Where(t => t.IsAnomaly);
            return Ok(new
            {
                total = all.Count,
                anomalies = anomalies.Count(),
                latestForecast = _forecast.CurrentForecast
            });
        }
    }
}
