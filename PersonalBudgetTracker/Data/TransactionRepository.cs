using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PersonalBudgetTracker.Models;

namespace PersonalBudgetTracker.Data
{
    public class TransactionRepository : IRepository<Transaction>
    {
        public List<Transaction> GetAll()
        {
            var list = new List<Transaction>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT TransactionID, Amount, [Date], [Type], Category, [Description] FROM Transactions ORDER BY [Date] DESC";
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string type = reader["Type"].ToString();
                        Transaction t = type == "Income"
                            ? (Transaction)new IncomeTransaction()
                            : new ExpenseTransaction();

                        t.TransactionID = (int)reader["TransactionID"];
                        t.Amount = (decimal)reader["Amount"];
                        t.Date = (DateTime)reader["Date"];
                        t.Category = reader["Category"].ToString();
                        t.Description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString();
                        list.Add(t);
                    }
                }
            }
            return list;
        }

        public void Add(Transaction item)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO Transactions (Amount, [Date], [Type], Category, [Description]) 
                                 VALUES (@Amount, @Date, @Type, @Category, @Desc)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Amount", item.Amount);
                    cmd.Parameters.AddWithValue("@Date", item.Date.Date);
                    cmd.Parameters.AddWithValue("@Type", item.Type);
                    cmd.Parameters.AddWithValue("@Category", item.Category);
                    cmd.Parameters.AddWithValue("@Desc", string.IsNullOrWhiteSpace(item.Description) ? (object)DBNull.Value : item.Description);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Transaction item)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE Transactions 
                                 SET Amount = @Amount, [Date] = @Date, [Type] = @Type, Category = @Category, [Description] = @Desc 
                                 WHERE TransactionID = @ID";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", item.TransactionID);
                    cmd.Parameters.AddWithValue("@Amount", item.Amount);
                    cmd.Parameters.AddWithValue("@Date", item.Date.Date);
                    cmd.Parameters.AddWithValue("@Type", item.Type);
                    cmd.Parameters.AddWithValue("@Category", item.Category);
                    cmd.Parameters.AddWithValue("@Desc", string.IsNullOrWhiteSpace(item.Description) ? (object)DBNull.Value : item.Description);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Transactions WHERE TransactionID = @ID";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
