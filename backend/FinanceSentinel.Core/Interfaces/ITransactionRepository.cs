using FinanceSentinel.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceSentinel.Core.Interfaces
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction t);
        Task<IEnumerable<Transaction>> GetRecentAsync(int days);
        Task<IEnumerable<Transaction>> GetAllAsync();
    }
}
