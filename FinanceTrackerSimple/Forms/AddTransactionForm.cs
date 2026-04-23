using FinanceTrackerSimple.Models;
using FinanceTrackerSimple.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinanceTrackerSimple.Forms
{
    public partial class AddTransactionForm : Form
    {
        private FinanceManager _financeManager;
        private string _transactionType;

       
        /// <param name="manager"
        /// <param name="type"
        public AddTransactionForm(FinanceManager manager, string type)
        {
            InitializeComponent();

            _financeManager = manager;
            _transactionType = type;

            this.Text = $"Добавить {type}";

            LoadCategories();

            dtpDate.Value = DateTime.Now;

            btnSave.Click += btnSave_Click;
        }

        private void LoadCategories()
        {
            var categories = _financeManager.GetCategoriesByType(_transactionType);

            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

            if (categories.Any())
                cmbCategory.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректную сумму (число)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Сумма должна быть положительной", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var transaction = new Transaction
            {
                Amount = amount,
                Date = dtpDate.Value,
                Comment = txtComment.Text,
                Category = cmbCategory.SelectedItem as Category
            };

            _financeManager.AddTransaction(transaction);

            DialogResult = DialogResult.OK;

            Close();
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true; 
            }

            if (e.KeyChar == ',' && txtAmount.Text.Contains(','))
            {
                e.Handled = true;
            }
        }
    }
}
