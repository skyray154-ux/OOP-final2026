using System;
using System.Drawing;
using System.Windows.Forms;
using PersonalBudgetTracker.Data;
using PersonalBudgetTracker.Models;

namespace PersonalBudgetTracker.Forms
{
    public class TransactionForm : Form
    {
        private DataGridView dgv;
        private DateTimePicker dtpDate;
        private TextBox txtAmount, txtCategory, txtDesc;
        private ComboBox cmbType;
        private ErrorProvider errorProvider = new ErrorProvider();
        private TransactionRepository repo = new TransactionRepository();
        private int selectedId = 0;

        public TransactionForm()
        {
            Text = "Transaction Management";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;

            // Input Controls (Required fields highlighted in LightYellow)
            Label lblDate = new Label { Text = "Date *", Location = new Point(20, 20), AutoSize = true };
            dtpDate = new DateTimePicker { Location = new Point(110, 17), Width = 160, Format = DateTimePickerFormat.Short };

            Label lblType = new Label { Text = "Type *", Location = new Point(20, 55), AutoSize = true };
            cmbType = new ComboBox { Location = new Point(110, 52), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.LightYellow };
            cmbType.Items.AddRange(new[] { "Expense", "Income" });
            cmbType.SelectedIndex = 0;

            Label lblAmount = new Label { Text = "Amount *", Location = new Point(20, 90), AutoSize = true };
            txtAmount = new TextBox { Location = new Point(110, 87), Width = 160, BackColor = Color.LightYellow };
            txtAmount.TextChanged += (s, e) => ValidateAmount();

            Label lblCat = new Label { Text = "Category *", Location = new Point(20, 125), AutoSize = true };
            txtCategory = new TextBox { Location = new Point(110, 122), Width = 160, BackColor = Color.LightYellow };

            Label lblDesc = new Label { Text = "Description", Location = new Point(20, 160), AutoSize = true };
            txtDesc = new TextBox { Location = new Point(110, 157), Width = 160 };

            Button btnAdd = new Button { Text = "Add", Location = new Point(20, 205), Width = 75 };
            btnAdd.Click += BtnAdd_Click;

            Button btnUpdate = new Button { Text = "Update", Location = new Point(105, 205), Width = 75 };
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = new Button { Text = "Delete", Location = new Point(190, 205), Width = 75 };
            btnDelete.Click += BtnDelete_Click;

            dgv = new DataGridView
            {
                Location = new Point(300, 20),
                Size = new Size(465, 420),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };
            dgv.CellClick += Dgv_CellClick;

            Controls.AddRange(new Control[] { lblDate, dtpDate, lblType, cmbType, lblAmount, txtAmount, lblCat, txtCategory, lblDesc, txtDesc, btnAdd, btnUpdate, btnDelete, dgv });
            Load += (s, e) => RefreshGrid();
        }

        private bool ValidateAmount()
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal val) || val <= 0)
            {
                errorProvider.SetError(txtAmount, "Amount must be a number greater than 0.");
                return false;
            }
            errorProvider.SetError(txtAmount, "");
            return true;
        }

        private bool ValidateInputs()
        {
            bool valid = ValidateAmount();
            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                errorProvider.SetError(txtCategory, "Category is required.");
                valid = false;
            }
            else
            {
                errorProvider.SetError(txtCategory, "");
            }
            return valid;
        }

        private Transaction BuildTransactionFromForm()
        {
            Transaction t = cmbType.SelectedItem.ToString() == "Income"
                ? (Transaction)new IncomeTransaction()
                : new ExpenseTransaction();

            t.TransactionID = selectedId;
            t.Date = dtpDate.Value;
            t.Amount = decimal.Parse(txtAmount.Text);
            t.Category = txtCategory.Text.Trim();
            t.Description = txtDesc.Text.Trim();
            return t;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            try
            {
                repo.Add(BuildTransactionFromForm());
                ClearForm();
                RefreshGrid();
            }
            catch (Exception ex) { MessageBox.Show("Error adding transaction: " + ex.Message); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Select a transaction from the list first."); return; }
            if (!ValidateInputs()) return;
            try
            {
                repo.Update(BuildTransactionFromForm());
                ClearForm();
                RefreshGrid();
            }
            catch (Exception ex) { MessageBox.Show("Error updating transaction: " + ex.Message); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Select a transaction to delete."); return; }
            try
            {
                repo.Delete(selectedId);
                ClearForm();
                RefreshGrid();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting transaction: " + ex.Message); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex].DataBoundItem as Transaction;
            if (row == null) return;

            selectedId = row.TransactionID;
            dtpDate.Value = row.Date;
            cmbType.SelectedItem = row.Type;
            txtAmount.Text = row.Amount.ToString("0.00");
            txtCategory.Text = row.Category;
            txtDesc.Text = row.Description;
        }

        private void RefreshGrid() => dgv.DataSource = repo.GetAll();

        private void ClearForm()
        {
            selectedId = 0;
            txtAmount.Clear();
            txtCategory.Clear();
            txtDesc.Clear();
            errorProvider.Clear();
        }
    }
}
