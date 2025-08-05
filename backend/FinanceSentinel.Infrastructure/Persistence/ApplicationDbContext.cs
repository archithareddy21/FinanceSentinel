using FinanceSentinel.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceSentinel.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    }
}
