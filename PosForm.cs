using System.ComponentModel;
using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    /// <summary>The cashier screen: pick products, build a cart, take cash or put it on utang.
    /// Layout is in PosForm.Designer.cs (ReceiptForm is in its own file).</summary>
    public partial class PosForm : Form
    {
        private StoreService _svc = null!;
        private readonly BindingList<CartLine> _cart = new();      // generic, UI-aware collection

        /// <summary>Only used by the Visual Studio Designer.</summary>
        public PosForm()
        {
            InitializeComponent();
        }

        public PosForm(StoreService svc) : this()
        {
            _svc = svc;
            gridCart.DataSource = _cart;
            cboPayment.SelectedIndex = 0;       // Cash (this also hides the utang panel)
        }

        // ------------------------------------------------------------------ events from the Designer
        private void PosForm_Load(object? sender, EventArgs e)
        {
            LoadProducts();
            LoadCustomers(null);
            txtSearch.Focus();
        }

        private void PosForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5) { DoCheckout(); e.Handled = true; }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e) => LoadProducts();

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtSearch.Text.Length > 0)
            {
                AddSelectedToCart();
                txtSearch.Clear();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Down && gridProducts.Rows.Count > 0) { gridProducts.Focus(); }
        }

        private void gridProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AddSelectedToCart(); }
        private void gridCart_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) ChangeQuantity(); }
        private void btnAddToCart_Click(object? sender, EventArgs e) => AddSelectedToCart();
        private void btnChangeQty_Click(object? sender, EventArgs e) => ChangeQuantity();
        private void btnRemove_Click(object? sender, EventArgs e) => RemoveSelected();
        private void btnClearCart_Click(object? sender, EventArgs e) => ClearCart(true);
        private void cboPayment_SelectedIndexChanged(object? sender, EventArgs e) => UpdatePaymentUi();
        private void txtCash_TextChanged(object? sender, EventArgs e) => UpdateChange();
        private void btnExact_Click(object? sender, EventArgs e) => txtCash.Text = _cart.Sum(c => c.LineTotal).ToString("0.00");
        private void btnNewCustomer_Click(object? sender, EventArgs e) => AddCustomerQuick();
        private void btnCheckout_Click(object? sender, EventArgs e) => DoCheckout();

        // ------------------------------------------------------------------ data
        private void LoadProducts()
        {
            Ui.Guard(() =>
            {
                int? keepId = gridProducts.CurrentRow?.Tag as int?;
                gridProducts.Rows.Clear();
                foreach (Product p in _svc.GetProducts(txtSearch.Text))
                {
                    int i = gridProducts.Rows.Add(p.Name, p.Category, p.SellPrice.ToString("N2"), p.Stock);
                    DataGridViewRow row = gridProducts.Rows[i];
                    row.Tag = p.Id;
                    if (p.Stock == 0) row.DefaultCellStyle.ForeColor = Color.Gray;
                    else if (p.IsLowStock) row.DefaultCellStyle.BackColor = Ui.LowStockBack;
                    if (keepId == p.Id) row.Selected = true;
                }
            });
        }

        private void LoadCustomers(int? selectId)
        {
            Ui.Guard(() =>
            {
                cboCustomer.Items.Clear();
                foreach (Customer c in _svc.GetCustomers())
                {
                    int idx = cboCustomer.Items.Add(new Choice(c.Id, $"{c.Name}  (owes {c.Balance:N2})"));
                    if (selectId == c.Id) cboCustomer.SelectedIndex = idx;
                }
            });
        }

        // ------------------------------------------------------------------ cart actions
        private void AddSelectedToCart()
        {
            if (gridProducts.CurrentRow?.Tag is not int productId)
            {
                lblStatus.Text = "Select a product first.";
                return;
            }

            try
            {
                int qty = (int)nudQty.Value;
                Product p = _svc.GetProduct(productId);
                CartLine? existing = _cart.FirstOrDefault(c => c.ProductId == productId);
                int newQty = (existing?.Quantity ?? 0) + qty;

                _svc.EnsureStock(productId, newQty);        // throws InsufficientStockException

                if (existing == null)
                    _cart.Add(new CartLine { ProductId = p.Id, ProductName = p.Name, Quantity = qty, UnitPrice = p.SellPrice });
                else
                {
                    existing.Quantity = newQty;
                    _cart.ResetItem(_cart.IndexOf(existing));
                }

                nudQty.Value = 1;
                lblStatus.Text = "";
                UpdateTotals();
            }
            catch (InsufficientStockException ex) { lblStatus.Text = ex.Message; }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadProducts(); }
        }

        private CartLine? SelectedCartLine()
        {
            int i = gridCart.CurrentRow?.Index ?? -1;
            return i >= 0 && i < _cart.Count ? _cart[i] : null;
        }

        private void ChangeQuantity()
        {
            CartLine? line = SelectedCartLine();
            if (line == null) return;

            string? input = Ui.Prompt(this, "Change Quantity", $"New quantity for {line.ProductName}:", line.Quantity.ToString());
            if (input == null) return;

            try
            {
                if (!int.TryParse(input, out int qty) || qty <= 0)
                    throw new ValidationException("Please enter a whole number of 1 or more.");
                _svc.EnsureStock(line.ProductId, qty);
                line.Quantity = qty;
                _cart.ResetItem(_cart.IndexOf(line));
                UpdateTotals();
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); }
        }

        private void RemoveSelected()
        {
            CartLine? line = SelectedCartLine();
            if (line == null) return;
            _cart.Remove(line);
            UpdateTotals();
        }

        private void ClearCart(bool ask)
        {
            if (_cart.Count == 0) return;
            if (ask && !Ui.Confirm("Remove all items from the cart?")) return;
            _cart.Clear();
            txtCash.Clear();
            UpdateTotals();
        }

        // ------------------------------------------------------------------ totals / payment ui
        private decimal CartTotal() => _cart.Sum(c => c.LineTotal);

        private void UpdateTotals()
        {
            lblTotal.Text = "TOTAL: " + Ui.Peso(CartTotal());
            UpdateChange();
        }

        private void UpdatePaymentUi()
        {
            bool cash = cboPayment.SelectedIndex == 0;
            panelCash.Visible = cash;
            panelUtang.Visible = !cash;
            if (!cash) LoadCustomers((cboCustomer.SelectedItem as Choice)?.Id);
        }

        private void UpdateChange()
        {
            if (Ui.TryParseMoney(txtCash.Text, out decimal cash))
            {
                decimal change = cash - CartTotal();
                lblChange.Text = change >= 0 ? "Change: " + Ui.Peso(change) : "Short: " + Ui.Peso(-change);
                lblChange.ForeColor = change >= 0 ? Ui.Success : Ui.Danger;
            }
            else
            {
                lblChange.Text = "Change: " + Ui.Peso(0);
                lblChange.ForeColor = Color.Black;
            }
        }

        private void AddCustomerQuick()
        {
            using var dlg = new CustomerEditDialog(_svc, null);
            if (dlg.ShowDialog(this) == DialogResult.OK) LoadCustomers(dlg.SavedCustomerId);
        }

        // ------------------------------------------------------------------ checkout
        private void DoCheckout()
        {
            if (_cart.Count == 0) { lblStatus.Text = "The cart is empty."; return; }

            PaymentType type = cboPayment.SelectedIndex == 0 ? PaymentType.Cash : PaymentType.Utang;
            decimal tendered = 0;
            int? customerId = null;

            if (type == PaymentType.Cash)
            {
                if (!Ui.TryParseMoney(txtCash.Text, out tendered))
                {
                    lblStatus.Text = "Enter the cash received (numbers only).";
                    txtCash.Focus();
                    return;
                }
            }
            else
            {
                customerId = (cboCustomer.SelectedItem as Choice)?.Id;
                if (customerId == null)
                {
                    lblStatus.Text = "Choose a customer for utang (or click + New).";
                    return;
                }
            }

            try
            {
                Sale sale = _svc.Checkout(_cart.ToList(), type, tendered, customerId);

                using (var receipt = new ReceiptForm(_svc.BuildReceipt(sale)))
                    receipt.ShowDialog(this);

                ClearCart(false);
                lblStatus.Text = "";
                LoadProducts();
                LoadCustomers(null);
                cboPayment.SelectedIndex = 0;
                txtSearch.Clear();
                txtSearch.Focus();
            }
            catch (InsufficientStockException ex)
            {
                lblStatus.Text = ex.Message;
                Ui.Error(ex.Message + "\n\nPlease adjust the quantity in the cart.");
                LoadProducts();
            }
            catch (SmallBizException ex)
            {
                lblStatus.Text = ex.Message;
                Ui.Error(ex.Message);
                LoadProducts();
            }
            catch (Exception ex)
            {
                Ui.Error("Unexpected error. The sale was NOT recorded.\n\n" + ex.Message);
            }
        }
    }
}
