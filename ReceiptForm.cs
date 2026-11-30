namespace SmallBizTrackG4.UI
{
    /// <summary>Shows the receipt text in a monospace box. Layout is in ReceiptForm.Designer.cs.</summary>
    internal partial class ReceiptForm : Form
    {
        /// <summary>Only used by the Visual Studio Designer.</summary>
        public ReceiptForm()
        {
            InitializeComponent();
        }

        public ReceiptForm(string text) : this()
        {
            txtReceipt.Text = text;
        }

        private void btnCopy_Click(object? sender, EventArgs e)
        {
            try { Clipboard.SetText(txtReceipt.Text); } catch (Exception) { /* clipboard busy */ }
        }

        private void ReceiptForm_Shown(object? sender, EventArgs e)
        {
            txtReceipt.SelectionLength = 0;
            btnDone.Focus();
        }
    }
}
