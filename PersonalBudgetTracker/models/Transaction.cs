using System;

namespace PersonalBudgetTracker.Models
{
    public abstract class Transaction
    {
        public int TransactionID { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public abstract string Type { get; }

        // Polymorphic method: returns +Amount for income, -Amount for expense
        public abstract decimal GetSignedAmount();
    }

    public class IncomeTransaction : Transaction
    {
        public override string Type => "Income";
        public override decimal GetSignedAmount() => Amount;
    }

    public class ExpenseTransaction : Transaction
    {
        public override string Type => "Expense";
        public override decimal GetSignedAmount() => -Amount;
    }
}
