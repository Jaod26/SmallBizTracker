using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    /// <summary>Add a new product, or edit an existing one when 'existing' is given.
    /// Layout is in ProductEditDialog.Designer.cs.</summary>
    internal partial class ProductEditDialog : Form
    {
        private StoreService _svc = null!;
        private Product? _existing;

        public int SavedProductId { get; private set; }

        /// <summary>Only used by the Visual Studio Designer.</summary>
        public ProductEditDialog()
        {
            InitializeComponent();
        }

        public ProductEditDialog(StoreService svc, Product? existing) : this()
        {
            _svc = svc;
            _existing = existing;

            Text = existing == null ? "Add Product" : "Edit Product";
            cboCategory.Items.AddRange(_svc.GetCategories().Cast<object>().ToArray());

            if (existing != null)
            {
                txtName.Text = existing.Name;
                cboCategory.Text = existing.Category;
                txtBuy.Text = existing.BuyPrice.ToString("0.00");
                txtSell.Text = existing.SellPrice.ToString("0.00");
                nudStock.Value = Math.Min(existing.Stock, (int)nudStock.Maximum);
                nudReorder.Value = Math.Min(existing.ReorderLevel, (int)nudReorder.Maximum);
            }
            else if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
        }

        private void ProductEditDialog_Shown(object? sender, EventArgs e) => txtName.Focus();

        private void btnSuggest_Click(object? sender, EventArgs e)
        {
            if (!Ui.TryParseMoney(txtBuy.Text, out decimal buy) || buy < 0)
            {
                Ui.Warn("Enter a valid buying price first.");
                return;
            }
            txtSell.Text = Math.Round(buy * 1.2m, 2).ToString("0.00");
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!Ui.TryParseMoney(txtBuy.Text, out decimal buy))
            {
                Ui.Error("Buying price is not a valid number.");
                txtBuy.Focus();
                return;
            }
            if (!Ui.TryParseMoney(txtSell.Text, out decimal sell))
            {
                Ui.Error("Selling price is not a valid number.");
                txtSell.Focus();
                return;
            }
            if (sell < buy && !Ui.Confirm("The selling price is LOWER than the buying price (you will lose money).\n\nSave anyway?"))
                return;

            try
            {
                string name = txtName.Text, category = cboCategory.Text;
                int stock = (int)nudStock.Value, reorder = (int)nudReorder.Value;

                if (_existing == null)
                    SavedProductId = _svc.AddProduct(name, category, buy, sell, stock, reorder).Id;
                else
                {
                    _svc.UpdateProduct(_existing.Id, name, category, buy, sell, stock, reorder);
                    SavedProductId = _existing.Id;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); }
            catch (Exception ex) { Ui.Error("Unexpected error:\n" + ex.Message); }
        }
    }
}
