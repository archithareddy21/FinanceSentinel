namespace FinanceSentinel.Core.Entities
{
    public enum Category { Income, Expense, Transfer, Investment, Other }

    public class Transaction
    {
        public System.Guid Id { get; set; }
        public System.DateTime Timestamp { get; set; }
        public decimal Amount { get; set; } // income positive, expense negative
        public string Description { get; set; } = string.Empty;
        public Category Category { get; set; }
        public string Source { get; set; } = string.Empty;
        public bool IsAnomaly { get; set; }
        public string? AnomalyReason { get; set; }
    }
}
