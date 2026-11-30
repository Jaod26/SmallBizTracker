using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    // The layout (buttons, labels, colors) lives in MainForm.Designer.cs -> edit it by
    // double-clicking MainForm.cs in Solution Explorer. This file only has the logic.
    public partial class MainForm : Form
    {
        private StoreService _svc = null!;
        private AutoSaveWorker _autoSave = null!;
        private LowStockMonitor _monitor = null!;

        /// <summary>Only used by the Visual Studio Designer so it can draw the form. The app uses the constructor below.</summary>
        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(StoreService svc, AutoSaveWorker autoSave, LowStockMonitor monitor) : this()
        {
            _svc = svc;
            _autoSave = autoSave;
            _monitor = monitor;

            _svc.DataChanged += OnDataChanged;
            _monitor.LowStockChanged += OnLowStockChanged;      // raised on a worker thread!
            _autoSave.SaveFailed += OnSaveFailed;                // raised on a worker thread!
            refreshTimer.Start();
        }

        // ---------------------------------------------------------------- events from the Designer
        private void MainForm_Load(object? sender, EventArgs e)
        {
            RefreshDashboard();
            // The monitor thread may have reported before this form existed, so ask once right now.
            OnLowStockChanged(_svc.GetLowStockProducts());
        }

        private void refreshTimer_Tick(object? sender, EventArgs e) => RefreshDashboard();

        private void btnCashier_Click(object? sender, EventArgs e) => Open(new PosForm(_svc));
        private void btnProducts_Click(object? sender, EventArgs e) => Open(new ProductsForm(_svc));
        private void btnUtang_Click(object? sender, EventArgs e) => Open(new UtangForm(_svc));
        private void btnDaily_Click(object? sender, EventArgs e) => Open(new ReportsForm(_svc, monthly: false));
        private void btnMonthly_Click(object? sender, EventArgs e) => Open(new ReportsForm(_svc, monthly: true));
        private void btnExit_Click(object? sender, EventArgs e) => Close();

        private void Open(Form form)
        {
            using (form) form.ShowDialog(this);
            RefreshDashboard();
        }

        // ---------------------------------------------------------------- dashboard
        private void RefreshDashboard()
        {
            Ui.Guard(() =>
            {
                SalesSummary today = _svc.GetTodaySummary();
                lblSales.Text = Ui.Peso(today.TotalSales);
                lblProfit.Text = Ui.Peso(today.Profit);
                lblUtang.Text = Ui.Peso(_svc.GetTotalUtang());

                lstActivity.BeginUpdate();
                lstActivity.Items.Clear();
                foreach (string line in _svc.GetRecentActivity()) lstActivity.Items.Add(line);
                lstActivity.EndUpdate();
            });
        }

        private void OnDataChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) { SafeBeginInvoke(RefreshDashboard); return; }
            RefreshDashboard();
        }

        // Called from the LowStockMonitor THREAD -> must hop to the UI thread.
        private void OnLowStockChanged(IReadOnlyList<Product> low)
        {
            SafeBeginInvoke(() =>
            {
                lblLow.Text = low.Count.ToString();
                lblLow.ForeColor = low.Count > 0 ? Ui.Danger : Color.Black;
                lblStatus.Text = low.Count == 0
                    ? "All products are well stocked."
                    : "Low stock: " + string.Join(", ", low.Take(6).Select(p => $"{p.Name} ({p.Stock})"))
                      + (low.Count > 6 ? $" +{low.Count - 6} more" : "");
            });
        }

        // Called from the AutoSave THREAD.
        private void OnSaveFailed(string message)
        {
            SafeBeginInvoke(() => lblStatus.Text = "WARNING: auto-save failed - " + message.Replace("\n", " "));
        }

        private void SafeBeginInvoke(Action action)
        {
            try
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(action);
            }
            catch (InvalidOperationException) { /* form is closing */ }
        }

        // ---------------------------------------------------------------- closing
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel) return;

            // save first, while the workers are still running, so we can cancel the close if saving fails
            try { _svc.SaveIfDirty(); }
            catch (SmallBizException ex)
            {
                var answer = MessageBox.Show(
                    "Your latest changes could not be saved:\n\n" + ex.Message +
                    "\n\nQuit anyway and lose them?",
                    "Save failed", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer == DialogResult.No) { e.Cancel = true; return; }
            }

            refreshTimer.Stop();
            _svc.DataChanged -= OnDataChanged;
            _monitor.LowStockChanged -= OnLowStockChanged;
            _autoSave.SaveFailed -= OnSaveFailed;
            _monitor.Dispose();
            try { _autoSave.Stop(); } catch (SmallBizException) { /* user already chose to quit */ }
        }
    }
}
