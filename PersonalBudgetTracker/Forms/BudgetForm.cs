using System;
using System.Drawing;
using System.Windows.Forms;
using PersonalBudgetTracker.Data;
using PersonalBudgetTracker.Models;

namespace PersonalBudgetTracker.Forms
{
    public class BudgetForm : Form
    {
        private DataGridView dgv;
        private NumericUpDown numMonth, numYear;
        private TextBox txtAmount;
        private ErrorProvider errorProvider = new ErrorProvider();
        private BudgetRepository repo = new BudgetRepository();

        public BudgetForm()
        {
            Text = "Budget Management";
            Size = new Size(720, 420);
            StartPosition = FormStartPosition.CenterParent;

            Label lblMonth = new Label { Text = "Month *", Location = new Point(20, 25), AutoSize = true };
            numMonth = new NumericUpDown { Location = new Point(110, 22), Width = 120, Minimum = 1, Maximum = 12, Value = DateTime.Now.Month };

            Label lblYear = new Label { Text = "Year *", Location = new Point(20, 60), AutoSize = true };
            numYear = new NumericUpDown { Location = new Point(110, 57), Width = 120, Minimum = 2000, Maximum = 2100, Value = DateTime.Now.Year };

            Label lblAmount = new Label { Text = "Budget Goal *", Location = new Point(20, 95), AutoSize = true };
            txtAmount = new TextBox { Location = new Point(110, 92), Width = 120, BackColor = Color.LightYellow };

            Button btnSave = new Button { Text = "Save / Update Goal", Location = new Point(20, 140), Width = 210, Height = 32 };
            btnSave.Click += BtnSave_Click;

            dgv = new DataGridView
            {
                Location = new Point(260, 20),
                Size = new Size(425, 340),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            Controls.AddRange(new Control[] { lblMonth, numMonth, lblYear, numYear, lblAmount, txtAmount, btnSave, dgv });
            Load += (s, e) => dgv.DataSource = repo.GetAll();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                errorProvider.SetError(txtAmount, "Enter a valid budget amount > 0.");
                return;
            }

            try
            {
                repo.Add(new Budget
                {
                    Month = (int)numMonth.Value,
                    Year = (int)numYear.Value,
                    Amount = amount
                });
                txtAmount.Clear();
                dgv.DataSource = repo.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving budget: " + ex.Message);
            }
        }
    }
}
