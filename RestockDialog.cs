using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    /// <summary>Add stock to a product; optionally update the buying/selling price.
    /// Layout is in RestockDialog.Designer.cs.</summary>
    internal partial class RestockDialog : Form
    {
        private StoreService _svc = null!;
        private Product _product = null!;

        /// <summary>Only used by the Visual Studio Designer.</summary>
        public RestockDialog()
        {
            InitializeComponent();
        }

        public RestockDialog(StoreService svc, Product product) : this()
        {
            _svc = svc;
            _product = product;

            Text = "Restock - " + product.Name;
            lblInfo.Text = $"{product.Name}\nCurrent stock: {product.Stock}";
            txtBuy.Text = product.BuyPrice.ToString("0.00");
            txtSell.Text = product.SellPrice.ToString("0.00");
        }

        private void RestockDialog_Shown(object? sender, EventArgs e)
        {
            nudQty.Select(0, nudQty.Text.Length);
            nudQty.Focus();
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (!Ui.TryParseMoney(txtBuy.Text, out decimal buy) || !Ui.TryParseMoney(txtSell.Text, out decimal sell))
            {
                Ui.Error("Prices must be valid numbers.");
                return;
            }
            try
            {
                _svc.Restock(_product.Id, (int)nudQty.Value,
                    buy != _product.BuyPrice ? (decimal?)buy : null,
                    sell != _product.SellPrice ? (decimal?)sell : null);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); }
            catch (OverflowException) { Ui.Error("That quantity is too large."); }
        }
    }
}
