#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class PosForm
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
            DataGridViewCellStyle prodHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle prodBodyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle prodPriceStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle prodStockStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cartHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cartBodyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cartQtyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cartPriceStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cartTotalStyle = new DataGridViewCellStyle();
            tableRoot = new TableLayoutPanel();
            groupProducts = new GroupBox();
            tableLeft = new TableLayoutPanel();
            txtSearch = new TextBox();
            gridProducts = new DataGridView();
            colProdName = new DataGridViewTextBoxColumn();
            colProdCategory = new DataGridViewTextBoxColumn();
            colProdPrice = new DataGridViewTextBoxColumn();
            colProdStock = new DataGridViewTextBoxColumn();
            panelAddRow = new FlowLayoutPanel();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            btnAddToCart = new Button();
            groupCart = new GroupBox();
            tableRight = new TableLayoutPanel();
            gridCart = new DataGridView();
            colCartItem = new DataGridViewTextBoxColumn();
            colCartQty = new DataGridViewTextBoxColumn();
            colCartPrice = new DataGridViewTextBoxColumn();
            colCartTotal = new DataGridViewTextBoxColumn();
            panelCartButtons = new FlowLayoutPanel();
            btnChangeQty = new Button();
            btnRemove = new Button();
            btnClearCart = new Button();
            lblTotal = new Label();
            panelPay = new FlowLayoutPanel();
            lblPayment = new Label();
            cboPayment = new ComboBox();
            panelCash = new FlowLayoutPanel();
            lblCash = new Label();
            txtCash = new TextBox();
            btnExact = new Button();
            lblChange = new Label();
            panelUtang = new FlowLayoutPanel();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            btnNewCustomer = new Button();
            tableBottom = new TableLayoutPanel();
            lblStatus = new Label();
            btnCheckout = new Button();
            tableRoot.SuspendLayout();
            groupProducts.SuspendLayout();
            tableLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridProducts).BeginInit();
            panelAddRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            groupCart.SuspendLayout();
            tableRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCart).BeginInit();
            panelCartButtons.SuspendLayout();
            panelPay.SuspendLayout();
            panelCash.SuspendLayout();
            panelUtang.SuspendLayout();
            tableBottom.SuspendLayout();
            SuspendLayout();
            //
            // tableRoot  (left: products, right: cart)
            //
            tableRoot.ColumnCount = 2;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tableRoot.Controls.Add(groupProducts, 0, 0);
            tableRoot.Controls.Add(groupCart, 1, 0);
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Name = "tableRoot";
            tableRoot.Padding = new Padding(8);
            tableRoot.RowCount = 1;
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoot.Size = new Size(1084, 661);
            tableRoot.TabIndex = 0;
            //
            // groupProducts
            //
            groupProducts.Controls.Add(tableLeft);
            groupProducts.Dock = DockStyle.Fill;
            groupProducts.Name = "groupProducts";
            groupProducts.TabIndex = 0;
            groupProducts.TabStop = false;
            groupProducts.Text = "Products (double-click to add; type a name + Enter for quick add)";
            //
            // tableLeft
            //
            tableLeft.ColumnCount = 1;
            tableLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLeft.Controls.Add(txtSearch, 0, 0);
            tableLeft.Controls.Add(gridProducts, 0, 1);
            tableLeft.Controls.Add(panelAddRow, 0, 2);
            tableLeft.Dock = DockStyle.Fill;
            tableLeft.Name = "tableLeft";
            tableLeft.Padding = new Padding(8);
            tableLeft.RowCount = 3;
            tableLeft.RowStyles.Add(new RowStyle());
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLeft.RowStyles.Add(new RowStyle());
            tableLeft.TabIndex = 0;
            //
            // txtSearch
            //
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search product name, category or ID...";
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            //
            // gridProducts
            //
            gridProducts.AllowUserToAddRows = false;
            gridProducts.AllowUserToDeleteRows = false;
            gridProducts.AllowUserToResizeRows = false;
            gridProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridProducts.BackgroundColor = Color.White;
            gridProducts.BorderStyle = BorderStyle.FixedSingle;
            prodHeaderStyle.BackColor = Color.FromArgb(67, 56, 202);
            prodHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            prodHeaderStyle.ForeColor = Color.White;
            prodHeaderStyle.SelectionBackColor = Color.FromArgb(67, 56, 202);
            gridProducts.ColumnHeadersDefaultCellStyle = prodHeaderStyle;
            gridProducts.ColumnHeadersHeight = 34;
            gridProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridProducts.Columns.AddRange(new DataGridViewColumn[] { colProdName, colProdCategory, colProdPrice, colProdStock });
            prodBodyStyle.SelectionBackColor = Color.FromArgb(220, 220, 255);
            prodBodyStyle.SelectionForeColor = Color.Black;
            gridProducts.DefaultCellStyle = prodBodyStyle;
            gridProducts.Dock = DockStyle.Fill;
            gridProducts.EnableHeadersVisualStyles = false;
            gridProducts.MultiSelect = false;
            gridProducts.Name = "gridProducts";
            gridProducts.ReadOnly = true;
            gridProducts.RowHeadersVisible = false;
            gridProducts.RowTemplate.Height = 28;
            gridProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProducts.TabIndex = 1;
            gridProducts.CellDoubleClick += gridProducts_CellDoubleClick;
            //
            // colProdName
            //
            colProdName.FillWeight = 220F;
            colProdName.HeaderText = "Product";
            colProdName.Name = "colProdName";
            colProdName.ReadOnly = true;
            colProdName.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colProdCategory
            //
            colProdCategory.FillWeight = 140F;
            colProdCategory.HeaderText = "Category";
            colProdCategory.Name = "colProdCategory";
            colProdCategory.ReadOnly = true;
            colProdCategory.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colProdPrice
            //
            prodPriceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colProdPrice.DefaultCellStyle = prodPriceStyle;
            colProdPrice.FillWeight = 90F;
            colProdPrice.HeaderText = "Price";
            colProdPrice.Name = "colProdPrice";
            colProdPrice.ReadOnly = true;
            colProdPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colProdStock
            //
            prodStockStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colProdStock.DefaultCellStyle = prodStockStyle;
            colProdStock.FillWeight = 70F;
            colProdStock.HeaderText = "Stock";
            colProdStock.Name = "colProdStock";
            colProdStock.ReadOnly = true;
            colProdStock.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // panelAddRow
            //
            panelAddRow.AutoSize = true;
            panelAddRow.Controls.Add(lblQty);
            panelAddRow.Controls.Add(nudQty);
            panelAddRow.Controls.Add(btnAddToCart);
            panelAddRow.Dock = DockStyle.Fill;
            panelAddRow.Name = "panelAddRow";
            panelAddRow.TabIndex = 2;
            panelAddRow.WrapContents = false;
            //
            // lblQty
            //
            lblQty.Anchor = AnchorStyles.Left;
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQty.Margin = new Padding(3, 6, 3, 6);
            lblQty.Name = "lblQty";
            lblQty.TabIndex = 0;
            lblQty.Text = "Qty:";
            //
            // nudQty
            //
            nudQty.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.Name = "nudQty";
            nudQty.Size = new Size(80, 25);
            nudQty.TabIndex = 1;
            nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAddToCart  (main button: purple)
            //
            btnAddToCart.BackColor = Color.FromArgb(67, 56, 202);
            btnAddToCart.Cursor = Cursors.Hand;
            btnAddToCart.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Margin = new Padding(3);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(150, 36);
            btnAddToCart.TabIndex = 2;
            btnAddToCart.Text = "Add to Cart  >>";
            btnAddToCart.UseVisualStyleBackColor = false;
            btnAddToCart.Click += btnAddToCart_Click;
            //
            // groupCart
            //
            groupCart.Controls.Add(tableRight);
            groupCart.Dock = DockStyle.Fill;
            groupCart.Name = "groupCart";
            groupCart.TabIndex = 1;
            groupCart.TabStop = false;
            groupCart.Text = "Cart";
            //
            // tableRight
            //
            tableRight.ColumnCount = 1;
            tableRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRight.Controls.Add(gridCart, 0, 0);
            tableRight.Controls.Add(panelCartButtons, 0, 1);
            tableRight.Controls.Add(lblTotal, 0, 2);
            tableRight.Controls.Add(panelPay, 0, 3);
            tableRight.Controls.Add(tableBottom, 0, 4);
            tableRight.Dock = DockStyle.Fill;
            tableRight.Name = "tableRight";
            tableRight.Padding = new Padding(8);
            tableRight.RowCount = 5;
            tableRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRight.RowStyles.Add(new RowStyle());
            tableRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tableRight.RowStyles.Add(new RowStyle());
            tableRight.RowStyles.Add(new RowStyle());
            tableRight.TabIndex = 0;
            //
            // gridCart  (filled from the cart list in PosForm.cs)
            //
            gridCart.AllowUserToAddRows = false;
            gridCart.AllowUserToDeleteRows = false;
            gridCart.AllowUserToResizeRows = false;
            gridCart.AutoGenerateColumns = false;
            gridCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCart.BackgroundColor = Color.White;
            gridCart.BorderStyle = BorderStyle.FixedSingle;
            cartHeaderStyle.BackColor = Color.FromArgb(67, 56, 202);
            cartHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cartHeaderStyle.ForeColor = Color.White;
            cartHeaderStyle.SelectionBackColor = Color.FromArgb(67, 56, 202);
            gridCart.ColumnHeadersDefaultCellStyle = cartHeaderStyle;
            gridCart.ColumnHeadersHeight = 34;
            gridCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridCart.Columns.AddRange(new DataGridViewColumn[] { colCartItem, colCartQty, colCartPrice, colCartTotal });
            cartBodyStyle.SelectionBackColor = Color.FromArgb(220, 220, 255);
            cartBodyStyle.SelectionForeColor = Color.Black;
            gridCart.DefaultCellStyle = cartBodyStyle;
            gridCart.Dock = DockStyle.Fill;
            gridCart.EnableHeadersVisualStyles = false;
            gridCart.MultiSelect = false;
            gridCart.Name = "gridCart";
            gridCart.ReadOnly = true;
            gridCart.RowHeadersVisible = false;
            gridCart.RowTemplate.Height = 28;
            gridCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCart.TabIndex = 0;
            gridCart.CellDoubleClick += gridCart_CellDoubleClick;
            //
            // colCartItem
            //
            colCartItem.DataPropertyName = "ProductName";
            colCartItem.FillWeight = 220F;
            colCartItem.HeaderText = "Item";
            colCartItem.Name = "colCartItem";
            colCartItem.ReadOnly = true;
            colCartItem.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colCartQty
            //
            cartQtyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCartQty.DataPropertyName = "Quantity";
            colCartQty.DefaultCellStyle = cartQtyStyle;
            colCartQty.FillWeight = 60F;
            colCartQty.HeaderText = "Qty";
            colCartQty.Name = "colCartQty";
            colCartQty.ReadOnly = true;
            colCartQty.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colCartPrice
            //
            cartPriceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cartPriceStyle.Format = "N2";
            colCartPrice.DataPropertyName = "UnitPrice";
            colCartPrice.DefaultCellStyle = cartPriceStyle;
            colCartPrice.FillWeight = 90F;
            colCartPrice.HeaderText = "Price";
            colCartPrice.Name = "colCartPrice";
            colCartPrice.ReadOnly = true;
            colCartPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colCartTotal
            //
            cartTotalStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cartTotalStyle.Format = "N2";
            colCartTotal.DataPropertyName = "LineTotal";
            colCartTotal.DefaultCellStyle = cartTotalStyle;
            colCartTotal.FillWeight = 100F;
            colCartTotal.HeaderText = "Total";
            colCartTotal.Name = "colCartTotal";
            colCartTotal.ReadOnly = true;
            colCartTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // panelCartButtons
            //
            panelCartButtons.AutoSize = true;
            panelCartButtons.Controls.Add(btnChangeQty);
            panelCartButtons.Controls.Add(btnRemove);
            panelCartButtons.Controls.Add(btnClearCart);
            panelCartButtons.Dock = DockStyle.Fill;
            panelCartButtons.Name = "panelCartButtons";
            panelCartButtons.TabIndex = 1;
            panelCartButtons.WrapContents = false;
            //
            // btnChangeQty
            //
            btnChangeQty.BackColor = Color.White;
            btnChangeQty.Cursor = Cursors.Hand;
            btnChangeQty.FlatAppearance.BorderColor = Color.LightGray;
            btnChangeQty.FlatStyle = FlatStyle.Flat;
            btnChangeQty.Margin = new Padding(3);
            btnChangeQty.Name = "btnChangeQty";
            btnChangeQty.Size = new Size(110, 36);
            btnChangeQty.TabIndex = 0;
            btnChangeQty.Text = "Change Qty";
            btnChangeQty.UseVisualStyleBackColor = false;
            btnChangeQty.Click += btnChangeQty_Click;
            //
            // btnRemove
            //
            btnRemove.BackColor = Color.White;
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.FlatAppearance.BorderColor = Color.LightGray;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Margin = new Padding(3);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(110, 36);
            btnRemove.TabIndex = 1;
            btnRemove.Text = "Remove Item";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            //
            // btnClearCart
            //
            btnClearCart.BackColor = Color.White;
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderColor = Color.LightGray;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Margin = new Padding(3);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(100, 36);
            btnClearCart.TabIndex = 2;
            btnClearCart.Text = "Clear Cart";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;
            //
            // lblTotal
            //
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(67, 56, 202);
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 2;
            lblTotal.Text = "TOTAL: ₱0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // panelPay  (payment type + cash or customer)
            //
            panelPay.AutoSize = true;
            panelPay.Controls.Add(lblPayment);
            panelPay.Controls.Add(cboPayment);
            panelPay.Controls.Add(panelCash);
            panelPay.Controls.Add(panelUtang);
            panelPay.Dock = DockStyle.Fill;
            panelPay.Name = "panelPay";
            panelPay.TabIndex = 3;
            //
            // lblPayment
            //
            lblPayment.Anchor = AnchorStyles.Left;
            lblPayment.AutoSize = true;
            lblPayment.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPayment.Margin = new Padding(3, 6, 3, 6);
            lblPayment.Name = "lblPayment";
            lblPayment.TabIndex = 0;
            lblPayment.Text = "Payment:";
            //
            // cboPayment
            //
            cboPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayment.FormattingEnabled = true;
            cboPayment.Items.AddRange(new object[] { "Cash", "Utang" });
            cboPayment.Name = "cboPayment";
            cboPayment.Size = new Size(110, 25);
            cboPayment.TabIndex = 1;
            cboPayment.SelectedIndexChanged += cboPayment_SelectedIndexChanged;
            //
            // panelCash  (shown when paying with Cash)
            //
            panelCash.AutoSize = true;
            panelCash.Controls.Add(lblCash);
            panelCash.Controls.Add(txtCash);
            panelCash.Controls.Add(btnExact);
            panelCash.Controls.Add(lblChange);
            panelCash.Name = "panelCash";
            panelCash.TabIndex = 2;
            panelCash.WrapContents = false;
            //
            // lblCash
            //
            lblCash.Anchor = AnchorStyles.Left;
            lblCash.AutoSize = true;
            lblCash.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCash.Margin = new Padding(3, 6, 3, 6);
            lblCash.Name = "lblCash";
            lblCash.TabIndex = 0;
            lblCash.Text = "Cash received:";
            //
            // txtCash
            //
            txtCash.Name = "txtCash";
            txtCash.Size = new Size(100, 25);
            txtCash.TabIndex = 1;
            txtCash.TextAlign = HorizontalAlignment.Right;
            txtCash.TextChanged += txtCash_TextChanged;
            //
            // btnExact
            //
            btnExact.BackColor = Color.White;
            btnExact.Cursor = Cursors.Hand;
            btnExact.FlatAppearance.BorderColor = Color.LightGray;
            btnExact.FlatStyle = FlatStyle.Flat;
            btnExact.Margin = new Padding(3);
            btnExact.Name = "btnExact";
            btnExact.Size = new Size(70, 36);
            btnExact.TabIndex = 2;
            btnExact.Text = "Exact";
            btnExact.UseVisualStyleBackColor = false;
            btnExact.Click += btnExact_Click;
            //
            // lblChange
            //
            lblChange.Anchor = AnchorStyles.Left;
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChange.Margin = new Padding(3, 6, 3, 6);
            lblChange.Name = "lblChange";
            lblChange.TabIndex = 3;
            lblChange.Text = "Change: ₱0.00";
            //
            // panelUtang  (shown when paying with Utang; PosForm.cs hides/shows the two panels)
            //
            panelUtang.AutoSize = true;
            panelUtang.Controls.Add(lblCustomer);
            panelUtang.Controls.Add(cboCustomer);
            panelUtang.Controls.Add(btnNewCustomer);
            panelUtang.Name = "panelUtang";
            panelUtang.TabIndex = 3;
            panelUtang.WrapContents = false;
            //
            // lblCustomer
            //
            lblCustomer.Anchor = AnchorStyles.Left;
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomer.Margin = new Padding(3, 6, 3, 6);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Customer:";
            //
            // cboCustomer
            //
            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(230, 25);
            cboCustomer.TabIndex = 1;
            //
            // btnNewCustomer
            //
            btnNewCustomer.BackColor = Color.White;
            btnNewCustomer.Cursor = Cursors.Hand;
            btnNewCustomer.FlatAppearance.BorderColor = Color.LightGray;
            btnNewCustomer.FlatStyle = FlatStyle.Flat;
            btnNewCustomer.Margin = new Padding(3);
            btnNewCustomer.Name = "btnNewCustomer";
            btnNewCustomer.Size = new Size(70, 36);
            btnNewCustomer.TabIndex = 2;
            btnNewCustomer.Text = "+ New";
            btnNewCustomer.UseVisualStyleBackColor = false;
            btnNewCustomer.Click += btnNewCustomer_Click;
            //
            // tableBottom  (status message + big checkout button)
            //
            tableBottom.AutoSize = true;
            tableBottom.ColumnCount = 2;
            tableBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableBottom.ColumnStyles.Add(new ColumnStyle());
            tableBottom.Controls.Add(lblStatus, 0, 0);
            tableBottom.Controls.Add(btnCheckout, 1, 0);
            tableBottom.Dock = DockStyle.Fill;
            tableBottom.Name = "tableBottom";
            tableBottom.RowCount = 1;
            tableBottom.RowStyles.Add(new RowStyle());
            tableBottom.TabIndex = 4;
            //
            // lblStatus
            //
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.ForeColor = Color.FromArgb(185, 28, 28);
            lblStatus.Name = "lblStatus";
            lblStatus.TabIndex = 0;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnCheckout
            //
            btnCheckout.BackColor = Color.FromArgb(67, 56, 202);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Dock = DockStyle.Right;
            btnCheckout.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Margin = new Padding(3);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(200, 48);
            btnCheckout.TabIndex = 1;
            btnCheckout.Text = "CHECKOUT  (F5)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            //
            // PosForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1084, 661);
            Controls.Add(tableRoot);
            Font = new Font("Segoe UI", 10F);
            KeyPreview = true;
            MinimumSize = new Size(960, 620);
            Name = "PosForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cashier - New Sale";
            Load += PosForm_Load;
            KeyDown += PosForm_KeyDown;
            tableRoot.ResumeLayout(false);
            groupProducts.ResumeLayout(false);
            tableLeft.ResumeLayout(false);
            tableLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridProducts).EndInit();
            panelAddRow.ResumeLayout(false);
            panelAddRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            groupCart.ResumeLayout(false);
            tableRight.ResumeLayout(false);
            tableRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridCart).EndInit();
            panelCartButtons.ResumeLayout(false);
            panelPay.ResumeLayout(false);
            panelPay.PerformLayout();
            panelCash.ResumeLayout(false);
            panelCash.PerformLayout();
            panelUtang.ResumeLayout(false);
            panelUtang.PerformLayout();
            tableBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableRoot;
        private GroupBox groupProducts;
        private TableLayoutPanel tableLeft;
        private TextBox txtSearch;
        private DataGridView gridProducts;
        private DataGridViewTextBoxColumn colProdName;
        private DataGridViewTextBoxColumn colProdCategory;
        private DataGridViewTextBoxColumn colProdPrice;
        private DataGridViewTextBoxColumn colProdStock;
        private FlowLayoutPanel panelAddRow;
        private Label lblQty;
        private NumericUpDown nudQty;
        private Button btnAddToCart;
        private GroupBox groupCart;
        private TableLayoutPanel tableRight;
        private DataGridView gridCart;
        private DataGridViewTextBoxColumn colCartItem;
        private DataGridViewTextBoxColumn colCartQty;
        private DataGridViewTextBoxColumn colCartPrice;
        private DataGridViewTextBoxColumn colCartTotal;
        private FlowLayoutPanel panelCartButtons;
        private Button btnChangeQty;
        private Button btnRemove;
        private Button btnClearCart;
        private Label lblTotal;
        private FlowLayoutPanel panelPay;
        private Label lblPayment;
        private ComboBox cboPayment;
        private FlowLayoutPanel panelCash;
        private Label lblCash;
        private TextBox txtCash;
        private Button btnExact;
        private Label lblChange;
        private FlowLayoutPanel panelUtang;
        private Label lblCustomer;
        private ComboBox cboCustomer;
        private Button btnNewCustomer;
        private TableLayoutPanel tableBottom;
        private Label lblStatus;
        private Button btnCheckout;
    }
}
