#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class CustomerEditDialog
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
            lblName = new Label();
            lblPhone = new Label();
            txtName = new TextBox();
            txtPhone = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblName.Location = new Point(15, 14);
            lblName.Name = "lblName";
            lblName.Size = new Size(110, 19);
            lblName.TabIndex = 0;
            lblName.Text = "Customer name:";
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhone.Location = new Point(15, 74);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(115, 19);
            lblPhone.TabIndex = 1;
            lblPhone.Text = "Phone (optional):";
            //
            // txtName
            //
            txtName.Location = new Point(15, 38);
            txtName.Name = "txtName";
            txtName.Size = new Size(330, 25);
            txtName.TabIndex = 2;
            //
            // txtPhone
            //
            txtPhone.Location = new Point(15, 98);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(330, 25);
            txtPhone.TabIndex = 3;
            //
            // btnSave
            //
            btnSave.Location = new Point(160, 150);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 36);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(255, 150);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 36);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // CustomerEditDialog
            //
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(365, 215);
            Controls.Add(lblName);
            Controls.Add(lblPhone);
            Controls.Add(txtName);
            Controls.Add(txtPhone);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CustomerEditDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Customer";
            Shown += CustomerEditDialog_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblPhone;
        private TextBox txtName;
        private TextBox txtPhone;
        private Button btnSave;
        private Button btnCancel;
    }
}
