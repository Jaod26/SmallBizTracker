#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class ProductEditDialog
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
            tableFields = new TableLayoutPanel();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblBuy = new Label();
            txtBuy = new TextBox();
            lblSell = new Label();
            panelSell = new FlowLayoutPanel();
            txtSell = new TextBox();
            btnSuggest = new Button();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblReorder = new Label();
            nudReorder = new NumericUpDown();
            lblHint = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            tableFields.SuspendLayout();
            panelSell.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudReorder).BeginInit();
            SuspendLayout();
            // 
            // tableFields
            // 
            tableFields.AutoSize = true;
            tableFields.ColumnCount = 2;
            tableFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tableFields.ColumnStyles.Add(new ColumnStyle());
            tableFields.Controls.Add(lblName, 0, 0);
            tableFields.Controls.Add(txtName, 1, 0);
            tableFields.Controls.Add(lblCategory, 0, 1);
            tableFields.Controls.Add(cboCategory, 1, 1);
            tableFields.Controls.Add(lblBuy, 0, 2);
            tableFields.Controls.Add(txtBuy, 1, 2);
            tableFields.Controls.Add(lblSell, 0, 3);
            tableFields.Controls.Add(panelSell, 1, 3);
            tableFields.Controls.Add(lblStock, 0, 4);
            tableFields.Controls.Add(nudStock, 1, 4);
            tableFields.Controls.Add(lblReorder, 0, 5);
            tableFields.Controls.Add(nudReorder, 1, 5);
            tableFields.Location = new Point(15, 15);
            tableFields.Name = "tableFields";
            tableFields.RowCount = 6;
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.Size = new Size(410, 240);
            tableFields.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblName.Location = new Point(3, 8);
            lblName.Margin = new Padding(3, 6, 3, 6);
            lblName.Name = "lblName";
            lblName.Size = new Size(107, 19);
            lblName.TabIndex = 0;
            lblName.Text = "Product name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(133, 5);
            txtName.Margin = new Padding(3, 5, 3, 5);
            txtName.Name = "txtName";
            txtName.Size = new Size(260, 25);
            txtName.TabIndex = 1;
            // 
            // lblCategory
            // 
            lblCategory.Anchor = AnchorStyles.Left;
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategory.Location = new Point(3, 42);
            lblCategory.Margin = new Padding(3, 6, 3, 6);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(76, 19);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category:";
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(133, 40);
            cboCategory.Margin = new Padding(3, 5, 3, 5);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(260, 25);
            cboCategory.TabIndex = 3;
            // 
            // lblBuy
            // 
            lblBuy.Anchor = AnchorStyles.Left;
            lblBuy.AutoSize = true;
            lblBuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuy.Location = new Point(3, 76);
            lblBuy.Margin = new Padding(3, 6, 3, 6);
            lblBuy.Name = "lblBuy";
            lblBuy.Size = new Size(120, 19);
            lblBuy.TabIndex = 4;
            lblBuy.Text = "Buying price (₱):";
            // 
            // txtBuy
            // 
            txtBuy.Location = new Point(133, 73);
            txtBuy.Margin = new Padding(3, 5, 3, 5);
            txtBuy.Name = "txtBuy";
            txtBuy.Size = new Size(110, 25);
            txtBuy.TabIndex = 5;
            txtBuy.TextAlign = HorizontalAlignment.Right;
            // 
            // lblSell
            // 
            lblSell.Anchor = AnchorStyles.Left;
            lblSell.AutoSize = true;
            lblSell.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSell.Location = new Point(3, 119);
            lblSell.Margin = new Padding(3, 6, 3, 6);
            lblSell.Name = "lblSell";
            lblSell.Size = new Size(119, 19);
            lblSell.TabIndex = 6;
            lblSell.Text = "Selling price (₱):";
            // 
            // panelSell
            // 
            panelSell.AutoSize = true;
            panelSell.Controls.Add(txtSell);
            panelSell.Controls.Add(btnSuggest);
            panelSell.Location = new Point(133, 108);
            panelSell.Margin = new Padding(3, 5, 3, 5);
            panelSell.Name = "panelSell";
            panelSell.Size = new Size(182, 42);
            panelSell.TabIndex = 7;
            panelSell.WrapContents = false;
            // 
            // txtSell
            // 
            txtSell.Location = new Point(3, 3);
            txtSell.Name = "txtSell";
            txtSell.Size = new Size(110, 25);
            txtSell.TabIndex = 0;
            txtSell.TextAlign = HorizontalAlignment.Right;
            // 
            // btnSuggest
            // 
            btnSuggest.BackColor = Color.White;
            btnSuggest.Cursor = Cursors.Hand;
            btnSuggest.FlatAppearance.BorderColor = Color.LightGray;
            btnSuggest.FlatStyle = FlatStyle.Flat;
            btnSuggest.Location = new Point(119, 3);
            btnSuggest.Name = "btnSuggest";
            btnSuggest.Size = new Size(60, 36);
            btnSuggest.TabIndex = 1;
            btnSuggest.Text = "+20%";
            btnSuggest.UseVisualStyleBackColor = false;
            btnSuggest.Click += btnSuggest_Click;
            // 
            // lblStock
            // 
            lblStock.Anchor = AnchorStyles.Left;
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStock.Location = new Point(3, 163);
            lblStock.Margin = new Padding(3, 6, 3, 6);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(108, 19);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stock on hand:";
            // 
            // nudStock
            // 
            nudStock.Location = new Point(133, 160);
            nudStock.Margin = new Padding(3, 5, 3, 5);
            nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(110, 25);
            nudStock.TabIndex = 9;
            // 
            // lblReorder
            // 
            lblReorder.Anchor = AnchorStyles.Left;
            lblReorder.AutoSize = true;
            lblReorder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReorder.Location = new Point(3, 196);
            lblReorder.Margin = new Padding(3, 6, 3, 6);
            lblReorder.Name = "lblReorder";
            lblReorder.Size = new Size(84, 38);
            lblReorder.TabIndex = 10;
            lblReorder.Text = "Low-stock warning at:";
            // 
            // nudReorder
            // 
            nudReorder.Location = new Point(133, 195);
            nudReorder.Margin = new Padding(3, 5, 3, 5);
            nudReorder.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudReorder.Name = "nudReorder";
            nudReorder.Size = new Size(110, 25);
            nudReorder.TabIndex = 11;
            nudReorder.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblHint
            // 
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(15, 300);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(410, 36);
            lblHint.TabIndex = 1;
            lblHint.Text = "Tip: click \"+20%\" to set the selling price to buying price + 20%.";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(240, 345);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 36);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(335, 345);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 36);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // ProductEditDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 400);
            Controls.Add(tableFields);
            Controls.Add(lblHint);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductEditDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Product";
            Shown += ProductEditDialog_Shown;
            tableFields.ResumeLayout(false);
            tableFields.PerformLayout();
            panelSell.ResumeLayout(false);
            panelSell.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudReorder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableFields;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblBuy;
        private TextBox txtBuy;
        private Label lblSell;
        private FlowLayoutPanel panelSell;
        private TextBox txtSell;
        private Button btnSuggest;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblReorder;
        private NumericUpDown nudReorder;
        private Label lblHint;
        private Button btnSave;
        private Button btnCancel;
    }
}
