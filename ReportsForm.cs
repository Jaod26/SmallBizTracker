using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    /// <summary>Daily sales (pick a date) or monthly sales (pick a month range).
    /// Layout is in ReportsForm.Designer.cs.</summary>
    public partial class ReportsForm : Form
    {
        private StoreService _svc = null!;
        private bool _monthly;

        private List<ReportRow> _rows = new();
        private SalesSummary _summary = new(0, 0, 0, 0, 0, 0, 0);

        /// <summary>Only used by the Visual Studio Designer.</summary>
        public ReportsForm()
        {
            InitializeComponent();
        }

        public ReportsForm(StoreService svc, bool monthly) : this()
        {
            _svc = svc;
            _monthly = monthly;

            Text = monthly ? "Monthly Sales Report" : "Daily Sales Report";
            colPeriod.HeaderText = monthly ? "Month" : "Date";

            // The Designer shows both layouts together. At run time we keep only the one that applies.
            lblDate.Visible = !monthly;
            btnToday.Visible = !monthly;
            lblFrom.Visible = monthly;
            lblTo.Visible = monthly;
            dtTo.Visible = monthly;

            if (monthly)
            {
                dtFrom.Format = DateTimePickerFormat.Custom;
                dtFrom.CustomFormat = "MMMM yyyy";
                dtFrom.ShowUpDown = true;
                dtFrom.Width = 140;
            }
        }

        // ------------------------------------------------------------------ events from the Designer
        private void ReportsForm_Load(object? sender, EventArgs e) => LoadReport();
        private void btnShow_Click(object? sender, EventArgs e) => LoadReport();
        private void btnToday_Click(object? sender, EventArgs e) { dtFrom.Value = DateTime.Today; LoadReport(); }
        private void btnExport_Click(object? sender, EventArgs e) => ExportCsv();
        private void btnClose_Click(object? sender, EventArgs e) => Close();

        // ------------------------------------------------------------------ report
        private void LoadReport()
        {
            DateTime from, toExclusive;
            if (_monthly)
            {
                from = new DateTime(dtFrom.Value.Year, dtFrom.Value.Month, 1);
                DateTime lastMonth = new(dtTo.Value.Year, dtTo.Value.Month, 1);
                if (lastMonth < from)
                {
                    Ui.Warn("The END month is earlier than the START month.");
                    return;
                }
                // first moment AFTER the last day of the end month, so sales made any time on the last day are included
                toExclusive = lastMonth.AddMonths(1);
            }
            else
            {
                from = dtFrom.Value.Date;
                toExclusive = from.AddDays(1);
            }

            Ui.Guard(() =>
            {
                _rows = _svc.GetSalesReport(from, toExclusive, _monthly);
                _summary = _svc.GetSummary(from, toExclusive);

                grid.Rows.Clear();
                foreach (ReportRow r in _rows)
                    grid.Rows.Add(r.Period, r.ProductId, r.ProductName, r.Quantity,
                                  r.Sales.ToString("N2"), r.Cost.ToString("N2"), r.Profit.ToString("N2"));

                int total = grid.Rows.Add("TOTAL", "", "", _rows.Sum(r => r.Quantity),
                    _summary.TotalSales.ToString("N2"), _summary.TotalCost.ToString("N2"), _summary.Profit.ToString("N2"));
                grid.Rows[total].DefaultCellStyle.Font = Ui.BoldFont;
                grid.Rows[total].DefaultCellStyle.BackColor = Ui.PrimaryLight;

                Text = _monthly
                    ? $"Monthly Sales Report ({from:MMM yyyy} - {toExclusive.AddDays(-1):MMM yyyy})"
                    : $"Daily Sales Report ({from:MMMM d, yyyy})";

                lblSummary.Text =
                    $"Transactions: {_summary.Transactions}      Total sales: {Ui.Peso(_summary.TotalSales)}      " +
                    $"Profit: {Ui.Peso(_summary.Profit)}\n" +
                    $"Cash sales: {Ui.Peso(_summary.CashSales)}      " +
                    $"Sold on utang (not yet collected): {Ui.Peso(_summary.UtangSales)}      " +
                    $"Utang payments received: {Ui.Peso(_summary.UtangCollected)}\n" +
                    $"Cash in hand from this period = cash sales + utang payments = " +
                    Ui.Peso(_summary.CashSales + _summary.UtangCollected);
                lblExport.Text = "";
            });
        }

        // Runs the file writing on its own thread so the window never freezes.
        private void ExportCsv()
        {
            if (_rows.Count == 0) { Ui.Info("There is nothing to export for this period."); return; }

            using var dlg = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = _monthly ? $"monthly-sales-{DateTime.Now:yyyyMMdd}.csv" : $"daily-sales-{dtFrom.Value:yyyyMMdd}.csv"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string path = dlg.FileName;
            List<ReportRow> rows = _rows;           // immutable records, safe to hand to the thread
            SalesSummary summary = _summary;

            btnExport.Enabled = false;
            lblExport.ForeColor = Color.Gray;
            lblExport.Text = "Exporting...";

            var worker = new Thread(() =>
            {
                string? error = null;
                try { ReportExporter.ExportCsv(path, rows, summary); }
                catch (Exception ex) { error = ex.Message; }

                try
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    BeginInvoke(() =>
                    {
                        btnExport.Enabled = true;
                        if (error == null) { lblExport.ForeColor = Ui.Success; lblExport.Text = "Saved: " + path; }
                        else { lblExport.Text = ""; Ui.Error("Export failed:\n" + error); }
                    });
                }
                catch (InvalidOperationException) { /* window closed while exporting */ }

            })
            { IsBackground = true, Name = "CsvExport" };
            worker.Start();
        }
    }
}
