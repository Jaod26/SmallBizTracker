#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class RestockDialog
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
            lblInfo = new Label();
            tableFields = new TableLayoutPanel();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            lblBuy = new Label();
            txtBuy = new TextBox();
            lblSell = new Label();
            txtSell = new TextBox();
            lblHint = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            tableFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            SuspendLayout();
            //
            // lblInfo
            //
            lblInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInfo.Location = new Point(15, 12);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(390, 48);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "Product name\nCurrent stock: 0";
            //
            // tableFields
            //
            tableFields.AutoSize = true;
            tableFields.ColumnCount = 2;
            tableFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableFields.Controls.Add(lblQty, 0, 0);
            tableFields.Controls.Add(nudQty, 1, 0);
            tableFields.Controls.Add(lblBuy, 0, 1);
            tableFields.Controls.Add(txtBuy, 1, 1);
            tableFields.Controls.Add(lblSell, 0, 2);
            tableFields.Controls.Add(txtSell, 1, 2);
            tableFields.Location = new Point(15, 65);
            tableFields.Name = "tableFields";
            tableFields.RowCount = 3;
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.RowStyles.Add(new RowStyle());
            tableFields.Size = new Size(390, 130);
            tableFields.TabIndex = 1;
            //
            // lblQty
            //
            lblQty.Anchor = AnchorStyles.Left;
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQty.Margin = new Padding(3, 6, 3, 6);
            lblQty.Name = "lblQty";
            lblQty.TabIndex = 0;
            lblQty.Text = "Quantity to add:";
            //
            // nudQty
            //
            nudQty.Margin = new Padding(3, 5, 3, 5);
            nudQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.Name = "nudQty";
            nudQty.Size = new Size(110, 25);
            nudQty.TabIndex = 1;
            nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblBuy
            //
            lblBuy.Anchor = AnchorStyles.Left;
            lblBuy.AutoSize = true;
            lblBuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuy.Margin = new Padding(3, 6, 3, 6);
            lblBuy.Name = "lblBuy";
            lblBuy.TabIndex = 2;
            lblBuy.Text = "Buying price (₱):";
            //
            // txtBuy
            //
            txtBuy.Margin = new Padding(3, 5, 3, 5);
            txtBuy.Name = "txtBuy";
            txtBuy.Size = new Size(110, 25);
            txtBuy.TabIndex = 3;
            txtBuy.TextAlign = HorizontalAlignment.Right;
            //
            // lblSell
            //
            lblSell.Anchor = AnchorStyles.Left;
            lblSell.AutoSize = true;
            lblSell.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSell.Margin = new Padding(3, 6, 3, 6);
            lblSell.Name = "lblSell";
            lblSell.TabIndex = 4;
            lblSell.Text = "Selling price (₱):";
            //
            // txtSell
            //
            txtSell.Margin = new Padding(3, 5, 3, 5);
            txtSell.Name = "txtSell";
            txtSell.Size = new Size(110, 25);
            txtSell.TabIndex = 5;
            txtSell.TextAlign = HorizontalAlignment.Right;
            //
            // lblHint
            //
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(15, 195);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(390, 22);
            lblHint.TabIndex = 2;
            lblHint.Text = "Change the prices only if the supplier price changed.";
            //
            // btnOk
            //
            btnOk.Location = new Point(215, 235);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(90, 36);
            btnOk.TabIndex = 3;
            btnOk.Text = "Add Stock";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(315, 235);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 36);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // RestockDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(420, 290);
            Controls.Add(lblInfo);
            Controls.Add(tableFields);
            Controls.Add(lblHint);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RestockDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Restock";
            Shown += RestockDialog_Shown;
            tableFields.ResumeLayout(false);
            tableFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInfo;
        private TableLayoutPanel tableFields;
        private Label lblQty;
        private NumericUpDown nudQty;
        private Label lblBuy;
        private TextBox txtBuy;
        private Label lblSell;
        private TextBox txtSell;
        private Label lblHint;
        private Button btnOk;
        private Button btnCancel;
    }
}
