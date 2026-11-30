#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class ProductsForm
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
            DataGridViewCellStyle buyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle sellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle stockStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle reorderStyle = new DataGridViewCellStyle();
            tableRoot = new TableLayoutPanel();
            txtSearch = new TextBox();
            grid = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colBuy = new DataGridViewTextBoxColumn();
            colSell = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colReorder = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            tableBottom = new TableLayoutPanel();
            panelButtons = new FlowLayoutPanel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnRestock = new Button();
            btnDelete = new Button();
            lblCount = new Label();
            btnClose = new Button();
            tableRoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            tableBottom.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            //
            // tableRoot
            //
            tableRoot.ColumnCount = 1;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRoot.Controls.Add(txtSearch, 0, 0);
            tableRoot.Controls.Add(grid, 0, 1);
            tableRoot.Controls.Add(tableBottom, 0, 2);
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Name = "tableRoot";
            tableRoot.Padding = new Padding(10);
            tableRoot.RowCount = 3;
            tableRoot.RowStyles.Add(new RowStyle());
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoot.RowStyles.Add(new RowStyle());
            tableRoot.Size = new Size(984, 601);
            tableRoot.TabIndex = 0;
            //
            // txtSearch
            //
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search name, category or ID...";
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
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
            grid.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colCategory, colBuy, colSell, colStock, colReorder, colStatus });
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
            grid.CellDoubleClick += grid_CellDoubleClick;
            //
            // colId
            //
            colId.FillWeight = 50F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colName
            //
            colName.FillWeight = 220F;
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colCategory
            //
            colCategory.FillWeight = 140F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colBuy
            //
            buyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBuy.DefaultCellStyle = buyStyle;
            colBuy.FillWeight = 90F;
            colBuy.HeaderText = "Buy Price";
            colBuy.Name = "colBuy";
            colBuy.ReadOnly = true;
            colBuy.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colSell
            //
            sellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSell.DefaultCellStyle = sellStyle;
            colSell.FillWeight = 90F;
            colSell.HeaderText = "Sell Price";
            colSell.Name = "colSell";
            colSell.ReadOnly = true;
            colSell.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colStock
            //
            stockStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colStock.DefaultCellStyle = stockStyle;
            colStock.FillWeight = 70F;
            colStock.HeaderText = "Stock";
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            colStock.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colReorder
            //
            reorderStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colReorder.DefaultCellStyle = reorderStyle;
            colReorder.FillWeight = 90F;
            colReorder.HeaderText = "Low-Stock Level";
            colReorder.Name = "colReorder";
            colReorder.ReadOnly = true;
            colReorder.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colStatus
            //
            colStatus.FillWeight = 90F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            tableBottom.TabIndex = 2;
            //
            // panelButtons
            //
            panelButtons.AutoSize = true;
            panelButtons.Controls.Add(btnAdd);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnRestock);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(lblCount);
            panelButtons.Dock = DockStyle.Fill;
            panelButtons.Name = "panelButtons";
            panelButtons.TabIndex = 0;
            //
            // btnAdd  (main button: purple)
            //
            btnAdd.BackColor = Color.FromArgb(67, 56, 202);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Margin = new Padding(3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 36);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add Product";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.BackColor = Color.White;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = Color.LightGray;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Margin = new Padding(3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 36);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            //
            // btnRestock
            //
            btnRestock.BackColor = Color.White;
            btnRestock.Cursor = Cursors.Hand;
            btnRestock.FlatAppearance.BorderColor = Color.LightGray;
            btnRestock.FlatStyle = FlatStyle.Flat;
            btnRestock.Margin = new Padding(3);
            btnRestock.Name = "btnRestock";
            btnRestock.Size = new Size(100, 36);
            btnRestock.TabIndex = 2;
            btnRestock.Text = "Restock";
            btnRestock.UseVisualStyleBackColor = false;
            btnRestock.Click += btnRestock_Click;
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
            btnDelete.Size = new Size(90, 36);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCount.Margin = new Padding(10, 8, 3, 3);
            lblCount.Name = "lblCount";
            lblCount.TabIndex = 4;
            lblCount.Text = "0 product(s)";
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
            // ProductsForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(984, 601);
            Controls.Add(tableRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(860, 500);
            Name = "ProductsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Products & Stocks";
            Load += ProductsForm_Load;
            tableRoot.ResumeLayout(false);
            tableRoot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            tableBottom.ResumeLayout(false);
            tableBottom.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelButtons.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableRoot;
        private TextBox txtSearch;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colBuy;
        private DataGridViewTextBoxColumn colSell;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colReorder;
        private DataGridViewTextBoxColumn colStatus;
        private TableLayoutPanel tableBottom;
        private FlowLayoutPanel panelButtons;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnRestock;
        private Button btnDelete;
        private Label lblCount;
        private Button btnClose;
    }
}
