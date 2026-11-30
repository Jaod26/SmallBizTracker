using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    /// <summary>Add or edit a customer (name + phone). Layout is in CustomerEditDialog.Designer.cs.</summary>
    internal partial class CustomerEditDialog : Form
    {
        private StoreService _svc = null!;
        private Customer? _existing;

        public int SavedCustomerId { get; private set; }

        /// <summary>Only used by the Visual Studio Designer.</summary>
        public CustomerEditDialog()
        {
            InitializeComponent();
        }

        public CustomerEditDialog(StoreService svc, Customer? existing) : this()
        {
            _svc = svc;
            _existing = existing;

            Text = existing == null ? "Add Customer" : "Edit Customer";
            if (existing != null) { txtName.Text = existing.Name; txtPhone.Text = existing.Phone; }
        }

        private void CustomerEditDialog_Shown(object? sender, EventArgs e)
        {
            txtName.Focus();
            txtName.SelectAll();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_existing == null)
                    SavedCustomerId = _svc.AddCustomer(txtName.Text, txtPhone.Text).Id;
                else
                {
                    _svc.UpdateCustomer(_existing.Id, txtName.Text, txtPhone.Text);
                    SavedCustomerId = _existing.Id;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); }
        }
    }
}
