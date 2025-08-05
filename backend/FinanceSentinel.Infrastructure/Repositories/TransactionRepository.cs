using FinanceSentinel.Core.Entities;
using FinanceSentinel.Core.Interfaces;
using FinanceSentinel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceSentinel.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _ctx;
        public TransactionRepository(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Transaction t)
        {
            await _ctx.Transactions.AddAsync(t);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Transaction>> GetRecentAsync(int days)
        {
            var cutoff = System.DateTime.UtcNow.AddDays(-days);
            return await _ctx.Transactions
                .AsNoTracking()
                .Where(t => t.Timestamp >= cutoff)
                .OrderByDescending(t => t.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetAllAsync()
            => await _ctx.Transactions.AsNoTracking().OrderByDescending(t => t.Timestamp).ToListAsync();
    }
}
