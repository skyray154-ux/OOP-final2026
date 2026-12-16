using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PersonalBudgetTracker.Models;

namespace PersonalBudgetTracker.Data
{
    public class BudgetRepository : IRepository<Budget>
    {
        public List<Budget> GetAll()
        {
            var list = new List<Budget>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT b.BudgetID, b.Amount, b.[Month], b.[Year],
                           ISNULL((SELECT SUM(t.Amount) FROM Transactions t 
                                   WHERE t.[Type] = 'Expense' 
                                     AND MONTH(t.[Date]) = b.[Month] 
                                     AND YEAR(t.[Date]) = b.[Year]), 0) AS ActualSpent
                    FROM Budgets b
                    ORDER BY b.[Year] DESC, b.[Month] DESC";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Budget
                        {
                            BudgetID = (int)reader["BudgetID"],
                            Amount = (decimal)reader["Amount"],
                            Month = (int)reader["Month"],
                            Year = (int)reader["Year"],
                            ActualSpent = (decimal)reader["ActualSpent"]
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Budget item)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                // Upsert logic: updates existing budget if Month/Year already exists
                string query = @"
                    IF EXISTS (SELECT 1 FROM Budgets WHERE [Month] = @Month AND [Year] = @Year)
                        UPDATE Budgets SET Amount = @Amount WHERE [Month] = @Month AND [Year] = @Year
                    ELSE
                        INSERT INTO Budgets (Amount, [Month], [Year]) VALUES (@Amount, @Month, @Year)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Amount", item.Amount);
                    cmd.Parameters.AddWithValue("@Month", item.Month);
                    cmd.Parameters.AddWithValue("@Year", item.Year);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Budget item) => Add(item);

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Budgets WHERE BudgetID = @ID", conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
