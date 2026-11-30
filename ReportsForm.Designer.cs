#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle bodyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle qtyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle salesStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle costStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle profitStyle = new DataGridViewCellStyle();
            tableRoot = new TableLayoutPanel();
            panelFilter = new FlowLayoutPanel();
            lblDate = new Label();
            lblFrom = new Label();
            dtFrom = new DateTimePicker();
            lblTo = new Label();
            dtTo = new DateTimePicker();
            btnShow = new Button();
            btnToday = new Button();
            grid = new DataGridView();
            colPeriod = new DataGridViewTextBoxColumn();
            colProductId = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colSales = new DataGridViewTextBoxColumn();
            colCost = new DataGridViewTextBoxColumn();
            colProfit = new DataGridViewTextBoxColumn();
            lblSummary = new Label();
            tableBottom = new TableLayoutPanel();
            panelButtons = new FlowLayoutPanel();
            btnExport = new Button();
            lblExport = new Label();
            btnClose = new Button();
            tableRoot.SuspendLayout();
            panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            tableBottom.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            //
            // tableRoot
            //
            tableRoot.ColumnCount = 1;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRoot.Controls.Add(panelFilter, 0, 0);
            tableRoot.Controls.Add(grid, 0, 1);
            tableRoot.Controls.Add(lblSummary, 0, 2);
            tableRoot.Controls.Add(tableBottom, 0, 3);
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Name = "tableRoot";
            tableRoot.Padding = new Padding(10);
            tableRoot.RowCount = 4;
            tableRoot.RowStyles.Add(new RowStyle());
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tableRoot.RowStyles.Add(new RowStyle());
            tableRoot.Size = new Size(984, 621);
            tableRoot.TabIndex = 0;
            //
            // panelFilter
            //
            // (The daily report shows "Date" + one picker. The monthly report shows
            //  "From month" / "To month". ReportsForm.cs hides the ones that don't apply.)
            panelFilter.AutoSize = true;
            panelFilter.Controls.Add(lblDate);
            panelFilter.Controls.Add(lblFrom);
            panelFilter.Controls.Add(dtFrom);
            panelFilter.Controls.Add(lblTo);
            panelFilter.Controls.Add(dtTo);
            panelFilter.Controls.Add(btnShow);
            panelFilter.Controls.Add(btnToday);
            panelFilter.Dock = DockStyle.Fill;
            panelFilter.Name = "panelFilter";
            panelFilter.TabIndex = 0;
            panelFilter.WrapContents = false;
            //
            // lblDate
            //
            lblDate.Anchor = AnchorStyles.Left;
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.Margin = new Padding(3, 6, 3, 6);
            lblDate.Name = "lblDate";
            lblDate.TabIndex = 0;
            lblDate.Text = "Date:";
            //
            // lblFrom
            //
            lblFrom.Anchor = AnchorStyles.Left;
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFrom.Margin = new Padding(3, 6, 3, 6);
            lblFrom.Name = "lblFrom";
            lblFrom.TabIndex = 1;
            lblFrom.Text = "From month:";
            //
            // dtFrom
            //
            dtFrom.Format = DateTimePickerFormat.Long;
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(230, 25);
            dtFrom.TabIndex = 2;
            //
            // lblTo
            //
            lblTo.Anchor = AnchorStyles.Left;
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTo.Margin = new Padding(3, 6, 3, 6);
            lblTo.Name = "lblTo";
            lblTo.TabIndex = 3;
            lblTo.Text = "To month:";
            //
            // dtTo
            //
            dtTo.CustomFormat = "MMMM yyyy";
            dtTo.Format = DateTimePickerFormat.Custom;
            dtTo.Name = "dtTo";
            dtTo.ShowUpDown = true;
            dtTo.Size = new Size(140, 25);
            dtTo.TabIndex = 4;
            //
            // btnShow  (main button: purple)
            //
            btnShow.BackColor = Color.FromArgb(67, 56, 202);
            btnShow.Cursor = Cursors.Hand;
            btnShow.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.ForeColor = Color.White;
            btnShow.Margin = new Padding(3);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(120, 36);
            btnShow.TabIndex = 5;
            btnShow.Text = "Show Report";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            //
            // btnToday
            //
            btnToday.BackColor = Color.White;
            btnToday.Cursor = Cursors.Hand;
            btnToday.FlatAppearance.BorderColor = Color.LightGray;
            btnToday.FlatStyle = FlatStyle.Flat;
            btnToday.Margin = new Padding(3);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(80, 36);
            btnToday.TabIndex = 6;
            btnToday.Text = "Today";
            btnToday.UseVisualStyleBackColor = false;
            btnToday.Click += btnToday_Click;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            headerStyle.BackColor = Color.FromArgb(67, 56, 202);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            headerStyle.SelectionBackColor = Color.FromArgb(67, 56, 202);
            grid.ColumnHeadersDefaultCellStyle = headerStyle;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.Columns.AddRange(new DataGridViewColumn[] { colPeriod, colProductId, colProductName, colQty, colSales, colCost, colProfit });
            bodyStyle.SelectionBackColor = Color.FromArgb(220, 220, 255);
            bodyStyle.SelectionForeColor = Color.Black;
            grid.DefaultCellStyle = bodyStyle;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 28;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.TabIndex = 1;
            //
            // colPeriod  (ReportsForm.cs changes the title to "Month" for the monthly report)
            //
            colPeriod.FillWeight = 100F;
            colPeriod.HeaderText = "Date";
            colPeriod.Name = "colPeriod";
            colPeriod.ReadOnly = true;
            colPeriod.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colProductId
            //
            colProductId.FillWeight = 80F;
            colProductId.HeaderText = "Product ID";
            colProductId.Name = "colProductId";
            colProductId.ReadOnly = true;
            colProductId.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colProductName
            //
            colProductName.FillWeight = 200F;
            colProductName.HeaderText = "Product Name";
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            colProductName.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colQty
            //
            qtyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colQty.DefaultCellStyle = qtyStyle;
            colQty.FillWeight = 80F;
            colQty.HeaderText = "Qty Sold";
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            colQty.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colSales
            //
            salesStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSales.DefaultCellStyle = salesStyle;
            colSales.FillWeight = 100F;
            colSales.HeaderText = "Total Sales";
            colSales.Name = "colSales";
            colSales.ReadOnly = true;
            colSales.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colCost
            //
            costStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCost.DefaultCellStyle = costStyle;
            colCost.FillWeight = 100F;
            colCost.HeaderText = "Total Cost";
            colCost.Name = "colCost";
            colCost.ReadOnly = true;
            colCost.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colProfit
            //
            profitStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colProfit.DefaultCellStyle = profitStyle;
            colProfit.FillWeight = 100F;
            colProfit.HeaderText = "Profit";
            colProfit.Name = "colProfit";
            colProfit.ReadOnly = true;
            colProfit.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // lblSummary
            //
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Name = "lblSummary";
            lblSummary.TabIndex = 2;
            lblSummary.Text = "Summary";
            //
            // tableBottom
            //
            tableBottom.AutoSize = true;
            tableBottom.ColumnCount = 2;
            tableBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableBottom.ColumnStyles.Add(new ColumnStyle());
            tableBottom.Controls.Add(panelButtons, 0, 0);
            tableBottom.Controls.Add(btnClose, 1, 0);
            tableBottom.Dock = DockStyle.Fill;
            tableBottom.Name = "tableBottom";
            tableBottom.RowCount = 1;
            tableBottom.RowStyles.Add(new RowStyle());
            tableBottom.TabIndex = 3;
            //
            // panelButtons
            //
            panelButtons.AutoSize = true;
            panelButtons.Controls.Add(btnExport);
            panelButtons.Controls.Add(lblExport);
            panelButtons.Dock = DockStyle.Fill;
            panelButtons.Name = "panelButtons";
            panelButtons.TabIndex = 0;
            panelButtons.WrapContents = false;
            //
            // btnExport
            //
            btnExport.BackColor = Color.White;
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderColor = Color.LightGray;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Margin = new Padding(3);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 36);
            btnExport.TabIndex = 0;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            //
            // lblExport
            //
            lblExport.AutoSize = true;
            lblExport.ForeColor = Color.FromArgb(21, 128, 61);
            lblExport.Margin = new Padding(8, 10, 3, 3);
            lblExport.Name = "lblExport";
            lblExport.TabIndex = 1;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.LightGray;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Margin = new Padding(3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 36);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            //
            // ReportsForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(984, 621);
            Controls.Add(tableRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(860, 520);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Report";
            Load += ReportsForm_Load;
            tableRoot.ResumeLayout(false);
            tableRoot.PerformLayout();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            tableBottom.ResumeLayout(false);
            tableBottom.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelButtons.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableRoot;
        private FlowLayoutPanel panelFilter;
        private Label lblDate;
        private Label lblFrom;
        private DateTimePicker dtFrom;
        private Label lblTo;
        private DateTimePicker dtTo;
        private Button btnShow;
        private Button btnToday;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colPeriod;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colSales;
        private DataGridViewTextBoxColumn colCost;
        private DataGridViewTextBoxColumn colProfit;
        private Label lblSummary;
        private TableLayoutPanel tableBottom;
        private FlowLayoutPanel panelButtons;
        private Button btnExport;
        private Label lblExport;
        private Button btnClose;
    }
}
