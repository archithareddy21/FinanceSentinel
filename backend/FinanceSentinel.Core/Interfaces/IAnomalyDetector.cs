using FinanceSentinel.Core.Entities;

namespace FinanceSentinel.Core.Interfaces
{
    public interface IAnomalyDetector
    {
        bool IsAnomalous(Transaction transaction, out string reason);
    }
}
