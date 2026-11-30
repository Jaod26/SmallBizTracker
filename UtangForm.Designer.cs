#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class UtangForm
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
            DataGridViewCellStyle custHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle custBodyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle custBalanceStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle histHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle histBodyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle histAmountStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle histRunningStyle = new DataGridViewCellStyle();
            tableRoot = new TableLayoutPanel();
            tableSplit = new TableLayoutPanel();
            groupCustomers = new GroupBox();
            tableLeft = new TableLayoutPanel();
            txtSearch = new TextBox();
            gridCustomers = new DataGridView();
            colCustomer = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colBalance = new DataGridViewTextBoxColumn();
            groupHistory = new GroupBox();
            panelHistoryInner = new Panel();
            gridHistory = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colRunning = new DataGridViewTextBoxColumn();
            tableBottom = new TableLayoutPanel();
            panelButtons = new FlowLayoutPanel();
            btnAddCustomer = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnReceive = new Button();
            btnAddUtang = new Button();
            lblTotal = new Label();
            btnClose = new Button();
            tableRoot.SuspendLayout();
            tableSplit.SuspendLayout();
            groupCustomers.SuspendLayout();
            tableLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCustomers).BeginInit();
            groupHistory.SuspendLayout();
            panelHistoryInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
            tableBottom.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            //
            // tableRoot
            //
            tableRoot.ColumnCount = 1;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRoot.Controls.Add(tableSplit, 0, 0);
            tableRoot.Controls.Add(tableBottom, 0, 1);
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Name = "tableRoot";
            tableRoot.Padding = new Padding(10);
            tableRoot.RowCount = 2;
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoot.RowStyles.Add(new RowStyle());
            tableRoot.Size = new Size(1034, 621);
            tableRoot.TabIndex = 0;
            //
            // tableSplit  (left: customers, right: history)
            //
            tableSplit.ColumnCount = 2;
            tableSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tableSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tableSplit.Controls.Add(groupCustomers, 0, 0);
            tableSplit.Controls.Add(groupHistory, 1, 0);
            tableSplit.Dock = DockStyle.Fill;
            tableSplit.Name = "tableSplit";
            tableSplit.RowCount = 1;
            tableSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableSplit.TabIndex = 0;
            //
            // groupCustomers
            //
            groupCustomers.Controls.Add(tableLeft);
            groupCustomers.Dock = DockStyle.Fill;
            groupCustomers.Name = "groupCustomers";
            groupCustomers.TabIndex = 0;
            groupCustomers.TabStop = false;
            groupCustomers.Text = "Customers (double-click to receive payment)";
            //
            // tableLeft
            //
            tableLeft.ColumnCount = 1;
            tableLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLeft.Controls.Add(txtSearch, 0, 0);
            tableLeft.Controls.Add(gridCustomers, 0, 1);
            tableLeft.Dock = DockStyle.Fill;
            tableLeft.Name = "tableLeft";
            tableLeft.Padding = new Padding(6);
            tableLeft.RowCount = 2;
            tableLeft.RowStyles.Add(new RowStyle());
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLeft.TabIndex = 0;
            //
            // txtSearch
            //
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search customer name or phone...";
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // gridCustomers
            //
            gridCustomers.AllowUserToAddRows = false;
            gridCustomers.AllowUserToDeleteRows = false;
            gridCustomers.AllowUserToResizeRows = false;
            gridCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCustomers.BackgroundColor = Color.White;
            gridCustomers.BorderStyle = BorderStyle.FixedSingle;
            custHeaderStyle.BackColor = Color.FromArgb(67, 56, 202);
            custHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            custHeaderStyle.ForeColor = Color.White;
            custHeaderStyle.SelectionBackColor = Color.FromArgb(67, 56, 202);
            gridCustomers.ColumnHeadersDefaultCellStyle = custHeaderStyle;
            gridCustomers.ColumnHeadersHeight = 34;
            gridCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridCustomers.Columns.AddRange(new DataGridViewColumn[] { colCustomer, colPhone, colBalance });
            custBodyStyle.SelectionBackColor = Color.FromArgb(220, 220, 255);
            custBodyStyle.SelectionForeColor = Color.Black;
            gridCustomers.DefaultCellStyle = custBodyStyle;
            gridCustomers.Dock = DockStyle.Fill;
            gridCustomers.EnableHeadersVisualStyles = false;
            gridCustomers.MultiSelect = false;
            gridCustomers.Name = "gridCustomers";
            gridCustomers.ReadOnly = true;
            gridCustomers.RowHeadersVisible = false;
            gridCustomers.RowTemplate.Height = 28;
            gridCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCustomers.TabIndex = 1;
            gridCustomers.CellDoubleClick += gridCustomers_CellDoubleClick;
            gridCustomers.SelectionChanged += gridCustomers_SelectionChanged;
            //
            // colCustomer
            //
            colCustomer.FillWeight = 200F;
            colCustomer.HeaderText = "Customer";
            colCustomer.Name = "colCustomer";
            colCustomer.ReadOnly = true;
            colCustomer.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colPhone
            //
            colPhone.FillWeight = 120F;
            colPhone.HeaderText = "Phone";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            colPhone.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colBalance
            //
            custBalanceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBalance.DefaultCellStyle = custBalanceStyle;
            colBalance.FillWeight = 120F;
            colBalance.HeaderText = "Balance (Utang)";
            colBalance.Name = "colBalance";
            colBalance.ReadOnly = true;
            colBalance.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // groupHistory
            //
            groupHistory.Controls.Add(panelHistoryInner);
            groupHistory.Dock = DockStyle.Fill;
            groupHistory.Name = "groupHistory";
            groupHistory.TabIndex = 1;
            groupHistory.TabStop = false;
            groupHistory.Text = "History";
            //
            // panelHistoryInner
            //
            panelHistoryInner.Controls.Add(gridHistory);
            panelHistoryInner.Dock = DockStyle.Fill;
            panelHistoryInner.Name = "panelHistoryInner";
            panelHistoryInner.Padding = new Padding(6);
            panelHistoryInner.TabIndex = 0;
            //
            // gridHistory
            //
            gridHistory.AllowUserToAddRows = false;
            gridHistory.AllowUserToDeleteRows = false;
            gridHistory.AllowUserToResizeRows = false;
            gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHistory.BackgroundColor = Color.White;
            gridHistory.BorderStyle = BorderStyle.FixedSingle;
            histHeaderStyle.BackColor = Color.FromArgb(67, 56, 202);
            histHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            histHeaderStyle.ForeColor = Color.White;
            histHeaderStyle.SelectionBackColor = Color.FromArgb(67, 56, 202);
            gridHistory.ColumnHeadersDefaultCellStyle = histHeaderStyle;
            gridHistory.ColumnHeadersHeight = 34;
            gridHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridHistory.Columns.AddRange(new DataGridViewColumn[] { colDate, colDescription, colAmount, colRunning });
            histBodyStyle.SelectionBackColor = Color.FromArgb(220, 220, 255);
            histBodyStyle.SelectionForeColor = Color.Black;
            gridHistory.DefaultCellStyle = histBodyStyle;
            gridHistory.Dock = DockStyle.Fill;
            gridHistory.EnableHeadersVisualStyles = false;
            gridHistory.MultiSelect = false;
            gridHistory.Name = "gridHistory";
            gridHistory.ReadOnly = true;
            gridHistory.RowHeadersVisible = false;
            gridHistory.RowTemplate.Height = 28;
            gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridHistory.TabIndex = 0;
            //
            // colDate
            //
            colDate.FillWeight = 140F;
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colDescription
            //
            colDescription.FillWeight = 220F;
            colDescription.HeaderText = "Description";
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            colDescription.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colAmount
            //
            histAmountStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAmount.DefaultCellStyle = histAmountStyle;
            colAmount.FillWeight = 100F;
            colAmount.HeaderText = "Amount";
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            colAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colRunning
            //
            histRunningStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colRunning.DefaultCellStyle = histRunningStyle;
            colRunning.FillWeight = 100F;
            colRunning.HeaderText = "Balance";
            colRunning.Name = "colRunning";
            colRunning.ReadOnly = true;
            colRunning.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            tableBottom.TabIndex = 1;
            //
            // panelButtons
            //
            panelButtons.AutoSize = true;
            panelButtons.Controls.Add(btnAddCustomer);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(btnReceive);
            panelButtons.Controls.Add(btnAddUtang);
            panelButtons.Controls.Add(lblTotal);
            panelButtons.Dock = DockStyle.Fill;
            panelButtons.Name = "panelButtons";
            panelButtons.TabIndex = 0;
            //
            // btnAddCustomer  (main button: purple)
            //
            btnAddCustomer.BackColor = Color.FromArgb(67, 56, 202);
            btnAddCustomer.Cursor = Cursors.Hand;
            btnAddCustomer.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnAddCustomer.FlatStyle = FlatStyle.Flat;
            btnAddCustomer.ForeColor = Color.White;
            btnAddCustomer.Margin = new Padding(3);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(130, 36);
            btnAddCustomer.TabIndex = 0;
            btnAddCustomer.Text = "Add Customer";
            btnAddCustomer.UseVisualStyleBackColor = false;
            btnAddCustomer.Click += btnAddCustomer_Click;
            //
            // btnEdit
            //
            btnEdit.BackColor = Color.White;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = Color.LightGray;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Margin = new Padding(3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(80, 36);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete  (danger button: red)
            //
            btnDelete.BackColor = Color.FromArgb(185, 28, 28);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Margin = new Padding(3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 36);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // btnReceive
            //
            btnReceive.BackColor = Color.White;
            btnReceive.Cursor = Cursors.Hand;
            btnReceive.FlatAppearance.BorderColor = Color.LightGray;
            btnReceive.FlatStyle = FlatStyle.Flat;
            btnReceive.Margin = new Padding(3);
            btnReceive.Name = "btnReceive";
            btnReceive.Size = new Size(150, 36);
            btnReceive.TabIndex = 3;
            btnReceive.Text = "Receive Payment";
            btnReceive.UseVisualStyleBackColor = false;
            btnReceive.Click += btnReceive_Click;
            //
            // btnAddUtang
            //
            btnAddUtang.BackColor = Color.White;
            btnAddUtang.Cursor = Cursors.Hand;
            btnAddUtang.FlatAppearance.BorderColor = Color.LightGray;
            btnAddUtang.FlatStyle = FlatStyle.Flat;
            btnAddUtang.Margin = new Padding(3);
            btnAddUtang.Name = "btnAddUtang";
            btnAddUtang.Size = new Size(100, 36);
            btnAddUtang.TabIndex = 4;
            btnAddUtang.Text = "Add Utang";
            btnAddUtang.UseVisualStyleBackColor = false;
            btnAddUtang.Click += btnAddUtang_Click;
            //
            // lblTotal
            //
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(185, 28, 28);
            lblTotal.Margin = new Padding(10, 8, 3, 3);
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total utang: ₱0.00";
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
            // UtangForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1034, 621);
            Controls.Add(tableRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 520);
            Name = "UtangForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Utang List";
            Load += UtangForm_Load;
            tableRoot.ResumeLayout(false);
            tableRoot.PerformLayout();
            tableSplit.ResumeLayout(false);
            groupCustomers.ResumeLayout(false);
            tableLeft.ResumeLayout(false);
            tableLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridCustomers).EndInit();
            groupHistory.ResumeLayout(false);
            panelHistoryInner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
            tableBottom.ResumeLayout(false);
            tableBottom.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelButtons.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableRoot;
        private TableLayoutPanel tableSplit;
        private GroupBox groupCustomers;
        private TableLayoutPanel tableLeft;
        private TextBox txtSearch;
        private DataGridView gridCustomers;
        private DataGridViewTextBoxColumn colCustomer;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colBalance;
        private GroupBox groupHistory;
        private Panel panelHistoryInner;
        private DataGridView gridHistory;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colRunning;
        private TableLayoutPanel tableBottom;
        private FlowLayoutPanel panelButtons;
        private Button btnAddCustomer;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnReceive;
        private Button btnAddUtang;
        private Label lblTotal;
        private Button btnClose;
    }
}
