using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonalBudgetTracker.Data;
using PersonalBudgetTracker.Models;

namespace PersonalBudgetTracker.Forms
{
    public class DashboardForm : Form
    {
        private Label lblIncome, lblExpenses, lblBudget, lblNet;
        private Panel chartPanel;
        private decimal currentIncome = 0m;
        private decimal currentExpenses = 0m;

        private TransactionRepository transRepo = new TransactionRepository();
        private BudgetRepository budgetRepo = new BudgetRepository();

        public DashboardForm()
        {
            Text = "Personal Budgeting - Current Month Dashboard";
            Size = new Size(750, 480);
            StartPosition = FormStartPosition.CenterScreen;

            // Navigation Buttons
            Button btnTransactions = new Button { Text = "Manage Transactions", Location = new Point(20, 20), Width = 160, Height = 35 };
            btnTransactions.Click += (s, e) => { new TransactionForm().ShowDialog(); LoadDashboardData(); };

            Button btnBudgets = new Button { Text = "Manage Budgets", Location = new Point(195, 20), Width = 160, Height = 35 };
            btnBudgets.Click += (s, e) => { new BudgetForm().ShowDialog(); LoadDashboardData(); };

            // Summary Labels
            lblIncome = new Label { Location = new Point(20, 80), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.DarkGreen, AutoSize = true };
            lblExpenses = new Label { Location = new Point(20, 115), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.DarkRed, AutoSize = true };
            lblBudget = new Label { Location = new Point(20, 150), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.Navy, AutoSize = true };
            lblNet = new Label { Location = new Point(20, 185), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            // Native Chart Panel (No external NuGet packages required)
            chartPanel = new Panel
            {
                Location = new Point(330, 75),
                Size = new Size(380, 340),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            chartPanel.Paint += ChartPanel_Paint;

            Controls.AddRange(new Control[] { btnTransactions, btnBudgets, lblIncome, lblExpenses, lblBudget, lblNet, chartPanel });
            Load += (s, e) => LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                int month = DateTime.Now.Month;
                int year = DateTime.Now.Year;

                var monthTrans = transRepo.GetAll()
                    .Where(t => t.Date.Month == month && t.Date.Year == year)
                    .ToList();

                currentIncome = monthTrans.OfType<IncomeTransaction>().Sum(t => t.Amount);
                currentExpenses = monthTrans.OfType<ExpenseTransaction>().Sum(t => t.Amount);
                decimal net = monthTrans.Sum(t => t.GetSignedAmount()); // Polymorphism

                var currentBudget = budgetRepo.GetAll()
                    .FirstOrDefault(b => b.Month == month && b.Year == year);
                decimal budgetGoal = currentBudget?.Amount ?? 0m;

                lblIncome.Text = $"Current Month Income:   {currentIncome:C}";
                lblExpenses.Text = $"Current Month Expenses: {currentExpenses:C}";
                lblBudget.Text = $"Monthly Budget Goal:    {(budgetGoal > 0 ? budgetGoal.ToString("C") : "Not Set")}";
                lblNet.Text = $"Net Balance:            {net:C}";

                // Redraw the bar chart
                chartPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard: " + ex.Message);
            }
        }

        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Title
            using (Font titleFont = new Font("Segoe UI", 10, FontStyle.Bold))
            {
                g.DrawString($"Income vs. Expenses ({DateTime.Now:MMMM yyyy})", titleFont, Brushes.Black, 65, 12);
            }

            int baseLineY = 285;
            int maxBarHeight = 210;
            decimal maxVal = Math.Max(currentIncome, currentExpenses);
            if (maxVal == 0) maxVal = 1; // Prevent divide by zero

            int incomeHeight = (int)((currentIncome / maxVal) * maxBarHeight);
            int expenseHeight = (int)((currentExpenses / maxVal) * maxBarHeight);

            // Baseline axis
            g.DrawLine(Pens.Gray, 40, baseLineY, 340, baseLineY);

            // Draw Income Bar
            Rectangle incomeRect = new Rectangle(85, baseLineY - incomeHeight, 75, incomeHeight);
            g.FillRectangle(Brushes.SeaGreen, incomeRect);
            g.DrawRectangle(Pens.DarkGreen, incomeRect);

            // Draw Expense Bar
            Rectangle expenseRect = new Rectangle(215, baseLineY - expenseHeight, 75, expenseHeight);
            g.FillRectangle(Brushes.IndianRed, expenseRect);
            g.DrawRectangle(Pens.DarkRed, expenseRect);

            // Labels & Values
            using (Font labelFont = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                g.DrawString(currentIncome.ToString("C0"), labelFont, Brushes.DarkGreen, 85, baseLineY - incomeHeight - 20);
                g.DrawString("Income", labelFont, Brushes.Black, 98, baseLineY + 8);

                g.DrawString(currentExpenses.ToString("C0"), labelFont, Brushes.DarkRed, 215, baseLineY - expenseHeight - 20);
                g.DrawString("Expenses", labelFont, Brushes.Black, 223, baseLineY + 8);
            }
        }
    }
}
