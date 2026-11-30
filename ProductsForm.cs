using SmallBizTrackG4.Models;
using SmallBizTrackG4.Services;

namespace SmallBizTrackG4.UI
{
    /// <summary>Add / edit / delete / restock products and see stock levels.
    /// Layout is in ProductsForm.Designer.cs (the two dialogs are in their own files).</summary>
    public partial class ProductsForm : Form
    {
        private StoreService _svc = null!;

        /// <summary>Only used by the Visual Studio Designer.</summary>
        public ProductsForm()
        {
            InitializeComponent();
        }

        public ProductsForm(StoreService svc) : this()
        {
            _svc = svc;
        }

        // ------------------------------------------------------------------ events from the Designer
        private void ProductsForm_Load(object? sender, EventArgs e) => LoadData();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => LoadData();
        private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) EditSelected(); }
        private void btnAdd_Click(object? sender, EventArgs e) => AddProduct();
        private void btnEdit_Click(object? sender, EventArgs e) => EditSelected();
        private void btnRestock_Click(object? sender, EventArgs e) => RestockSelected();
        private void btnDelete_Click(object? sender, EventArgs e) => DeleteSelected();
        private void btnClose_Click(object? sender, EventArgs e) => Close();

        // ------------------------------------------------------------------ data
        private void LoadData(int? selectId = null)
        {
            Ui.Guard(() =>
            {
                int? keep = selectId ?? (grid.CurrentRow?.Tag as int?);
                grid.Rows.Clear();
                List<Product> list = _svc.GetProducts(txtSearch.Text);
                foreach (Product p in list)
                {
                    string status = p.Stock == 0 ? "OUT OF STOCK" : p.IsLowStock ? "LOW STOCK" : "OK";
                    int i = grid.Rows.Add(p.Id, p.Name, p.Category, p.BuyPrice.ToString("N2"),
                                          p.SellPrice.ToString("N2"), p.Stock, p.ReorderLevel, status);
                    DataGridViewRow row = grid.Rows[i];
                    row.Tag = p.Id;
                    if (p.Stock == 0) { row.DefaultCellStyle.BackColor = Color.FromArgb(229, 231, 235); row.DefaultCellStyle.ForeColor = Color.DimGray; }
                    else if (p.IsLowStock) row.DefaultCellStyle.BackColor = Ui.LowStockBack;
                    if (keep == p.Id) { row.Selected = true; grid.CurrentCell = row.Cells[1]; }
                }
                lblCount.Text = $"{list.Count} product(s), {list.Count(p => p.IsLowStock)} low/out of stock";
            });
        }

        private int? SelectedId() => grid.CurrentRow?.Tag as int?;

        private bool RequireSelection(out int id)
        {
            int? sel = SelectedId();
            id = sel ?? 0;
            if (sel == null) Ui.Info("Please select a product first.");
            return sel != null;
        }

        private void AddProduct()
        {
            using var dlg = new ProductEditDialog(_svc, null);
            if (dlg.ShowDialog(this) == DialogResult.OK) LoadData(dlg.SavedProductId);
        }

        private void EditSelected()
        {
            if (!RequireSelection(out int id)) return;
            try
            {
                Product p = _svc.GetProduct(id);
                using var dlg = new ProductEditDialog(_svc, p);
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadData(id);
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadData(); }
        }

        private void RestockSelected()
        {
            if (!RequireSelection(out int id)) return;
            try
            {
                Product p = _svc.GetProduct(id);
                using var dlg = new RestockDialog(_svc, p);
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadData(id);
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadData(); }
        }

        private void DeleteSelected()
        {
            if (!RequireSelection(out int id)) return;
            try
            {
                Product p = _svc.GetProduct(id);
                if (!Ui.Confirm($"Delete \"{p.Name}\" ({p.Stock} in stock)?\n\nPast sales reports will keep their history.",
                                "Delete product"))
                    return;
                _svc.DeleteProduct(id);
                LoadData();
            }
            catch (SmallBizException ex) { Ui.Error(ex.Message); LoadData(); }
        }
    }
}
