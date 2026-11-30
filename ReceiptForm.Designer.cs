#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class ReceiptForm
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
            txtReceipt = new TextBox();
            panelButtons = new FlowLayoutPanel();
            btnDone = new Button();
            btnCopy = new Button();
            panelButtons.SuspendLayout();
            SuspendLayout();
            //
            // txtReceipt
            //
            txtReceipt.BackColor = Color.White;
            txtReceipt.Dock = DockStyle.Fill;
            txtReceipt.Font = new Font("Consolas", 10F);
            txtReceipt.Multiline = true;
            txtReceipt.Name = "txtReceipt";
            txtReceipt.ReadOnly = true;
            txtReceipt.ScrollBars = ScrollBars.Vertical;
            txtReceipt.TabIndex = 0;
            //
            // panelButtons
            //
            panelButtons.Controls.Add(btnDone);
            panelButtons.Controls.Add(btnCopy);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.FlowDirection = FlowDirection.RightToLeft;
            panelButtons.Location = new Point(0, 471);
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(8);
            panelButtons.Size = new Size(414, 50);
            panelButtons.TabIndex = 1;
            //
            // btnDone
            //
            btnDone.DialogResult = DialogResult.OK;
            btnDone.Location = new Point(276, 11);
            btnDone.Name = "btnDone";
            btnDone.Size = new Size(130, 34);
            btnDone.TabIndex = 0;
            btnDone.Text = "Done (Enter)";
            btnDone.UseVisualStyleBackColor = true;
            //
            // btnCopy
            //
            btnCopy.Location = new Point(180, 11);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(90, 34);
            btnCopy.TabIndex = 1;
            btnCopy.Text = "Copy";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            //
            // ReceiptForm
            //
            AcceptButton = btnDone;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnDone;
            ClientSize = new Size(414, 521);
            Controls.Add(txtReceipt);
            Controls.Add(panelButtons);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReceiptForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Receipt";
            Shown += ReceiptForm_Shown;
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtReceipt;
        private FlowLayoutPanel panelButtons;
        private Button btnDone;
        private Button btnCopy;
    }
}
