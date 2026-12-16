namespace PersonalBudgetTracker.Models
{
    public class Budget
    {
        public int BudgetID { get; set; }
        public decimal Amount { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        // Calculated properties for the Budget Performance grid
        public decimal ActualSpent { get; set; }
        public decimal Difference => Amount - ActualSpent;
    }
}
