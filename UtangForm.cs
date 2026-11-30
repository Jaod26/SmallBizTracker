using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    /// <summary>The utang (credit) list: customers, balances, history, payments.
    /// Layout is in UtangForm.Designer.cs (CustomerEditDialog is in its own file).</summary>
    public partial class UtangForm : Form
    {
        private StoreService _svc = null!;

        /// <summary>Only used by the Visual Studio Designer.</summary>
        public UtangForm()
        {
            InitializeComponent();
        }

        public UtangForm(StoreService svc) : this()
        {
            _svc = svc;
        }

        // ------------------------------------------------------------------ events from the Designer
        private void UtangForm_Load(object? sender, EventArgs e) => LoadCustomers();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => LoadCustomers();
        private void gridCustomers_SelectionChanged(object? sender, EventArgs e) => LoadHistory();
        private void gridCustomers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) ReceivePayment(); }
        private void btnAddCustomer_Click(object? sender, EventArgs e) => AddCustomer();
        private void btnEdit_Click(object? sender, EventArgs e) => EditCustomer();
        private void btnDelete_Click(object? sender, EventArgs e) => DeleteCustomer();
        private void btnReceive_Click(object? sender, EventArgs e) => ReceivePayment();
        private void btnAddUtang_Click(object? sender, EventArgs e) => AddUtang();
        private void btnClose_Click(object? sender, EventArgs e) => Close();

        // ------------------------------------------------------------------ data
        private void LoadCustomers(int? selectId = null)
        {
            Ui.Guard(() =>
            {
                int? keep = selectId ?? (gridCustomers.CurrentRow?.Tag as int?);
                gridCustomers.Rows.Clear();
                foreach (Customer c in _svc.GetCustomers(txtSearch.Text)
                                           .OrderByDescending(x => x.Balance).ThenBy(x => x.Name))
                {
                    int i = gridCustomers.Rows.Add(c.Name, c.Phone, c.Balance.ToString("N2"));
                    DataGridViewRow row = gridCustomers.Rows[i];
                    row.Tag = c.Id;
                    if (c.Balance > 0) row.Cells[2].Style.ForeColor = Ui.Danger;
                    else row.Cells[2].Style.ForeColor = Ui.Success;
                    if (keep == c.Id) { row.Selected = true; gridCustomers.CurrentCell = row.Cells[0]; }
                }
                lblTotal.Text = "Total utang: " + Ui.Peso(_svc.GetTotalUtang());
                LoadHistory();
            });
        }

        private void LoadHistory()
        {
            gridHistory.Rows.Clear();
            int? id = SelectedId();
            if (id == null) { groupHistory.Text = "History"; return; }

            try
            {
                Customer c = _svc.GetCustomer(id.Value);
                groupHistory.Text = $"History - {c.Name}  (balance {c.Balance:N2})";
                decimal running = 0;
                foreach (DebtEntry e in c.Entries.OrderBy(x => x.Date))
                {
                    running += e.Amount;
                    int i = gridHistory.Rows.Add(e.Date.ToString("yyyy-MM-dd HH:mm"), e.Description,
                        (e.Amount > 0 ? "+" : "") + e.Amount.ToString("N2"), running.ToString("N2"));
                    gridHistory.Rows[i].Cells[2].Style.ForeColor = e.Amount > 0 ? Ui.Danger : Ui.Success;
                }
                if (gridHistory.Rows.Count > 0)
                    gridHistory.FirstDisplayedScrollingRowIndex = gridHistory.Rows.Count - 1;
            }
            catch (SmallBizException) { /* customer vanished; list will refresh */ }
        }

        private int? SelectedId() => gridCustomers.CurrentRow?.Tag as int?;

        private bool RequireSelection(out int id)
        {
            int? sel = SelectedId();
            id = sel ?? 0;
            if (sel == null) Ui.Info("Please select a customer first.");
            return sel != null;
        }

        // ------------------------------------------------------------------ actions
        private void AddCustomer()
        {
            using var dlg = new CustomerEditDialog(_svc, null);
            if (dlg.ShowDialog(this) == DialogResult.OK) LoadCustomers(dlg.SavedCustomerId);
        }

        private void EditCustomer()
        {
            if (!RequireSelection(out int id)) return;
            try
            {
                Customer c = _svc.GetCustomer(id);
                using var dlg = new CustomerEditDialog(_svc, c);
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadCustomers(id);
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadCustomers(); }
        }

        private void DeleteCustomer()
        {
            if (!RequireSelection(out int id)) return;
            try
            {
                Customer c = _svc.GetCustomer(id);
                if (c.Balance > 0)
                {
                    Ui.Warn($"{c.Name} still owes {Ui.Peso(c.Balance)}.\n\nReceive the payment first, then delete the customer.");
                    return;
                }
                if (!Ui.Confirm($"Delete customer \"{c.Name}\"?", "Delete customer")) return;
                _svc.DeleteCustomer(id);
                LoadCustomers();
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadCustomers(); }
        }

        private void ReceivePayment()
        {
            if (!RequireSelection(out int id)) return;
            try
            {
                Customer c = _svc.GetCustomer(id);
                if (c.Balance <= 0) { Ui.Info($"{c.Name} has no utang. Nothing to collect."); return; }

                string? input = Ui.Prompt(this, "Receive Payment",
                    $"{c.Name} owes {Ui.Peso(c.Balance)}.\nHow much is being paid?", c.Balance.ToString("0.00"));
                if (input == null) return;

                if (!Ui.TryParseMoney(input, out decimal amount))
                    throw new InvalidPaymentException("Please enter a valid amount.");

                _svc.ReceivePayment(id, amount);
                LoadCustomers(id);
                Customer after = _svc.GetCustomer(id);
                Ui.Info(after.Balance == 0
                    ? $"{c.Name} is now fully paid. Salamat!"
                    : $"Payment received. Remaining balance: {Ui.Peso(after.Balance)}");
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadCustomers(); }
        }

        private void AddUtang()
        {
            if (!RequireSelection(out int id)) return;
            try
            {
                Customer c = _svc.GetCustomer(id);
                string? amountText = Ui.Prompt(this, "Add Utang", $"Amount to add to {c.Name}'s utang:");
                if (amountText == null) return;
                if (!Ui.TryParseMoney(amountText, out decimal amount))
                    throw new ValidationException("Please enter a valid amount.");

                string? note = Ui.Prompt(this, "Add Utang", "Note (optional, e.g. \"old notebook balance\"):");
                if (note == null) return;

                _svc.AddManualUtang(id, amount, note);
                LoadCustomers(id);
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadCustomers(); }
        }
    }
}
