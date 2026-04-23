using System;
using System.Windows.Forms;
using FinanceTrackerSimple.Forms;
using FinanceTrackerSimple.Models;

namespace FinanceTrackerSimple
{
    public partial class MainForm : Form
    {

        private FinanceManager _financeManager = new FinanceManager();

        public MainForm()
        {

            InitializeComponent();

            ConfigureDataGridView();

            RefreshTransactionsList();
            UpdateBalanceDisplay();
        }

        private void ConfigureDataGridView()
        {
            dgvTransactions.AutoGenerateColumns = false;

            dgvTransactions.Columns.Clear();

            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DateColumn",
                DataPropertyName = "Date",
                HeaderText = "Дата",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd.MM.yyyy"
                }
            });

            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AmountColumn",
                DataPropertyName = "AmountDisplay",
                HeaderText = "Сумма",
                Width = 100
            });

            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryColumn",
                DataPropertyName = "Category",
                HeaderText = "Категория",
                Width = 120
            });

            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CommentColumn",
                DataPropertyName = "Comment",
                HeaderText = "Комментарий",
                Width = 200
            });
        }

        private void RefreshTransactionsList()
        {
            var transactions = _financeManager.GetAllTransactions();

            dgvTransactions.DataSource = null;

            dgvTransactions.DataSource = transactions;
        }

        private void UpdateBalanceDisplay()
        {
            decimal balance = _financeManager.GetCurrentBalance();
            decimal income = _financeManager.GetIncomeTotal();
            decimal expense = _financeManager.GetExpenseTotal();

            lblBalance.Text = $"Баланс: {balance:C}";
            lblIncome.Text = $"Доходы: {income:C}";
            lblExpense.Text = $"Расходы: {expense:C}";

            lblBalance.ForeColor = balance >= 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            using (var form = new AddTransactionForm(_financeManager, "Доход"))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshTransactionsList();
                    UpdateBalanceDisplay();
                }
            }
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            using (var form = new AddTransactionForm(_financeManager, "Расход"))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshTransactionsList();
                    UpdateBalanceDisplay();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.CurrentRow == null)
            {
                MessageBox.Show("Выберите транзакцию для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var transaction = dgvTransactions.CurrentRow.DataBoundItem as Transaction;

            if (transaction != null)
            {
                var result = MessageBox.Show(
                    $"Удалить транзакцию на сумму {transaction.Amount:C}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _financeManager.DeleteTransaction(transaction.Id);

                    RefreshTransactionsList();
                    UpdateBalanceDisplay();
                }
            }
        }

        private void dgvTransactions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTransactions.Columns[e.ColumnIndex].Name == "AmountColumn" && e.Value != null)
            {
                var transaction = dgvTransactions.Rows[e.RowIndex].DataBoundItem as Transaction;

                if (transaction != null)
                {
                    if (transaction.Category.Type == "Расход")
                        e.CellStyle.ForeColor = System.Drawing.Color.Red;
                    else
                        e.CellStyle.ForeColor = System.Drawing.Color.Green;

                    e.CellStyle.Font = new System.Drawing.Font(dgvTransactions.Font, System.Drawing.FontStyle.Bold);
                }
            }
        }

        private void dgvTransactions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var transaction = dgvTransactions.Rows[e.RowIndex].DataBoundItem as Transaction;
                if (transaction != null)
                {
                    MessageBox.Show(
                        $"Сумма: {transaction.Amount:C}\n" +
                        $"Дата: {transaction.Date:dd.MM.yyyy}\n" +
                        $"Категория: {transaction.Category.Name}\n" +
                        $"Комментарий: {transaction.Comment}",
                        "Детали транзакции",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }

        }
    }
}
