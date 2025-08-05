using FinanceSentinel.Application.Services;
using FinanceSentinel.Core.Entities;
using Xunit;

namespace FinanceSentinel.Tests
{
    public class AnomalyDetectorTests
    {
        [Fact]
        public void NoAnomaly_WhenValuesConstant()
        {
            var detector = new AnomalyDetector(windowSize: 3, zThreshold: 2.0);
            for (int i = 0; i < 3; i++)
            {
                bool isAnomaly = detector.IsAnomalous(
                    new Transaction { Amount = -100m },
                    out string reason
                );
                Assert.False(isAnomaly);
                Assert.True(string.IsNullOrEmpty(reason));
            }
        }

        [Fact]
        public void DetectsAnomaly_WhenOutlierBeyondThreshold()
        {
            var detector = new AnomalyDetector(windowSize: 3, zThreshold: 1.0);
            // build baseline of three identical values
            detector.IsAnomalous(new Transaction { Amount = -100m }, out _);
            detector.IsAnomalous(new Transaction { Amount = -100m }, out _);
            detector.IsAnomalous(new Transaction { Amount = -100m }, out _);

            // now a large outlier
            bool isAnomaly = detector.IsAnomalous(
                new Transaction { Amount = -300m },
                out string reason
            );

            Assert.True(isAnomaly);
            Assert.Contains("Value anomaly", reason);
        }
    }
}
