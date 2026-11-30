#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SmallBizTrackG4.UI
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// (Change things by clicking controls in the Designer and using the Properties window.)
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            tableBody = new TableLayoutPanel();
            tableCards = new TableLayoutPanel();
            cardSales = new Panel();
            lblSales = new Label();
            lblSalesTitle = new Label();
            cardProfit = new Panel();
            lblProfit = new Label();
            lblProfitTitle = new Label();
            cardUtang = new Panel();
            lblUtang = new Label();
            lblUtangTitle = new Label();
            cardLow = new Panel();
            lblLow = new Label();
            lblLowTitle = new Label();
            tableNav = new TableLayoutPanel();
            btnCashier = new Button();
            btnProducts = new Button();
            btnUtang = new Button();
            btnDaily = new Button();
            btnMonthly = new Button();
            btnExit = new Button();
            groupActivity = new GroupBox();
            lstActivity = new ListBox();
            refreshTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            //
            // panelHeader
            //
            panelHeader.BackColor = Color.FromArgb(67, 56, 202);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(884, 84);
            panelHeader.TabIndex = 2;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SmallBizTrack";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.FromArgb(220, 220, 255);
            lblSubtitle.Location = new Point(24, 54);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(350, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Cashier, inventory and utang list for your sari-sari store";
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 639);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(884, 22);
            statusStrip.TabIndex = 1;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(869, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tableBody  (3 rows: cards, buttons, recent activity)
            //
            tableBody.ColumnCount = 1;
            tableBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableBody.Controls.Add(tableCards, 0, 0);
            tableBody.Controls.Add(tableNav, 0, 1);
            tableBody.Controls.Add(groupActivity, 0, 2);
            tableBody.Dock = DockStyle.Fill;
            tableBody.Location = new Point(0, 84);
            tableBody.Name = "tableBody";
            tableBody.RowCount = 3;
            tableBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tableBody.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableBody.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableBody.Size = new Size(884, 555);
            tableBody.TabIndex = 0;
            //
            // tableCards  (4 dashboard cards)
            //
            tableCards.ColumnCount = 4;
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableCards.Controls.Add(cardSales, 0, 0);
            tableCards.Controls.Add(cardProfit, 1, 0);
            tableCards.Controls.Add(cardUtang, 2, 0);
            tableCards.Controls.Add(cardLow, 3, 0);
            tableCards.Dock = DockStyle.Fill;
            tableCards.Location = new Point(3, 3);
            tableCards.Name = "tableCards";
            tableCards.Padding = new Padding(10, 10, 10, 0);
            tableCards.RowCount = 1;
            tableCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableCards.Size = new Size(878, 104);
            tableCards.TabIndex = 0;
            //
            // cardSales
            //
            cardSales.BackColor = Color.White;
            cardSales.Controls.Add(lblSales);
            cardSales.Controls.Add(lblSalesTitle);
            cardSales.Dock = DockStyle.Fill;
            cardSales.Margin = new Padding(5);
            cardSales.Name = "cardSales";
            cardSales.TabIndex = 0;
            //
            // lblSales
            //
            lblSales.Dock = DockStyle.Fill;
            lblSales.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSales.Name = "lblSales";
            lblSales.Padding = new Padding(10, 0, 0, 0);
            lblSales.TabIndex = 1;
            lblSales.Text = "-";
            lblSales.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblSalesTitle
            //
            lblSalesTitle.Dock = DockStyle.Top;
            lblSalesTitle.Font = new Font("Segoe UI", 10F);
            lblSalesTitle.ForeColor = Color.Gray;
            lblSalesTitle.Name = "lblSalesTitle";
            lblSalesTitle.Padding = new Padding(10, 8, 0, 0);
            lblSalesTitle.Size = new Size(200, 30);
            lblSalesTitle.TabIndex = 0;
            lblSalesTitle.Text = "Today's Sales";
            //
            // cardProfit
            //
            cardProfit.BackColor = Color.White;
            cardProfit.Controls.Add(lblProfit);
            cardProfit.Controls.Add(lblProfitTitle);
            cardProfit.Dock = DockStyle.Fill;
            cardProfit.Margin = new Padding(5);
            cardProfit.Name = "cardProfit";
            cardProfit.TabIndex = 1;
            //
            // lblProfit
            //
            lblProfit.Dock = DockStyle.Fill;
            lblProfit.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblProfit.Name = "lblProfit";
            lblProfit.Padding = new Padding(10, 0, 0, 0);
            lblProfit.TabIndex = 1;
            lblProfit.Text = "-";
            lblProfit.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblProfitTitle
            //
            lblProfitTitle.Dock = DockStyle.Top;
            lblProfitTitle.Font = new Font("Segoe UI", 10F);
            lblProfitTitle.ForeColor = Color.Gray;
            lblProfitTitle.Name = "lblProfitTitle";
            lblProfitTitle.Padding = new Padding(10, 8, 0, 0);
            lblProfitTitle.Size = new Size(200, 30);
            lblProfitTitle.TabIndex = 0;
            lblProfitTitle.Text = "Today's Profit";
            //
            // cardUtang
            //
            cardUtang.BackColor = Color.White;
            cardUtang.Controls.Add(lblUtang);
            cardUtang.Controls.Add(lblUtangTitle);
            cardUtang.Dock = DockStyle.Fill;
            cardUtang.Margin = new Padding(5);
            cardUtang.Name = "cardUtang";
            cardUtang.TabIndex = 2;
            //
            // lblUtang
            //
            lblUtang.Dock = DockStyle.Fill;
            lblUtang.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblUtang.Name = "lblUtang";
            lblUtang.Padding = new Padding(10, 0, 0, 0);
            lblUtang.TabIndex = 1;
            lblUtang.Text = "-";
            lblUtang.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblUtangTitle
            //
            lblUtangTitle.Dock = DockStyle.Top;
            lblUtangTitle.Font = new Font("Segoe UI", 10F);
            lblUtangTitle.ForeColor = Color.Gray;
            lblUtangTitle.Name = "lblUtangTitle";
            lblUtangTitle.Padding = new Padding(10, 8, 0, 0);
            lblUtangTitle.Size = new Size(200, 30);
            lblUtangTitle.TabIndex = 0;
            lblUtangTitle.Text = "Total Utang";
            //
            // cardLow
            //
            cardLow.BackColor = Color.White;
            cardLow.Controls.Add(lblLow);
            cardLow.Controls.Add(lblLowTitle);
            cardLow.Dock = DockStyle.Fill;
            cardLow.Margin = new Padding(5);
            cardLow.Name = "cardLow";
            cardLow.TabIndex = 3;
            //
            // lblLow
            //
            lblLow.Dock = DockStyle.Fill;
            lblLow.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLow.Name = "lblLow";
            lblLow.Padding = new Padding(10, 0, 0, 0);
            lblLow.TabIndex = 1;
            lblLow.Text = "-";
            lblLow.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblLowTitle
            //
            lblLowTitle.Dock = DockStyle.Top;
            lblLowTitle.Font = new Font("Segoe UI", 10F);
            lblLowTitle.ForeColor = Color.Gray;
            lblLowTitle.Name = "lblLowTitle";
            lblLowTitle.Padding = new Padding(10, 8, 0, 0);
            lblLowTitle.Size = new Size(200, 30);
            lblLowTitle.TabIndex = 0;
            lblLowTitle.Text = "Low Stock Items";
            //
            // tableNav  (6 big buttons: 3 columns x 2 rows)
            //
            tableNav.ColumnCount = 3;
            tableNav.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableNav.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableNav.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tableNav.Controls.Add(btnCashier, 0, 0);
            tableNav.Controls.Add(btnProducts, 1, 0);
            tableNav.Controls.Add(btnUtang, 2, 0);
            tableNav.Controls.Add(btnDaily, 0, 1);
            tableNav.Controls.Add(btnMonthly, 1, 1);
            tableNav.Controls.Add(btnExit, 2, 1);
            tableNav.Dock = DockStyle.Fill;
            tableNav.Location = new Point(3, 113);
            tableNav.Name = "tableNav";
            tableNav.Padding = new Padding(10);
            tableNav.RowCount = 2;
            tableNav.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableNav.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableNav.Size = new Size(878, 255);
            tableNav.TabIndex = 1;
            //
            // btnCashier  (main button: purple)
            //
            btnCashier.BackColor = Color.FromArgb(67, 56, 202);
            btnCashier.Cursor = Cursors.Hand;
            btnCashier.Dock = DockStyle.Fill;
            btnCashier.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnCashier.FlatStyle = FlatStyle.Flat;
            btnCashier.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnCashier.ForeColor = Color.White;
            btnCashier.Margin = new Padding(6);
            btnCashier.Name = "btnCashier";
            btnCashier.TabIndex = 0;
            btnCashier.Text = "Cashier / New Sale";
            btnCashier.UseVisualStyleBackColor = false;
            btnCashier.Click += btnCashier_Click;
            //
            // btnProducts
            //
            btnProducts.BackColor = Color.White;
            btnProducts.Cursor = Cursors.Hand;
            btnProducts.Dock = DockStyle.Fill;
            btnProducts.FlatAppearance.BorderColor = Color.LightGray;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnProducts.Margin = new Padding(6);
            btnProducts.Name = "btnProducts";
            btnProducts.TabIndex = 1;
            btnProducts.Text = "Products && Stocks";
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            //
            // btnUtang
            //
            btnUtang.BackColor = Color.White;
            btnUtang.Cursor = Cursors.Hand;
            btnUtang.Dock = DockStyle.Fill;
            btnUtang.FlatAppearance.BorderColor = Color.LightGray;
            btnUtang.FlatStyle = FlatStyle.Flat;
            btnUtang.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnUtang.Margin = new Padding(6);
            btnUtang.Name = "btnUtang";
            btnUtang.TabIndex = 2;
            btnUtang.Text = "Utang List";
            btnUtang.UseVisualStyleBackColor = false;
            btnUtang.Click += btnUtang_Click;
            //
            // btnDaily
            //
            btnDaily.BackColor = Color.White;
            btnDaily.Cursor = Cursors.Hand;
            btnDaily.Dock = DockStyle.Fill;
            btnDaily.FlatAppearance.BorderColor = Color.LightGray;
            btnDaily.FlatStyle = FlatStyle.Flat;
            btnDaily.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnDaily.Margin = new Padding(6);
            btnDaily.Name = "btnDaily";
            btnDaily.TabIndex = 3;
            btnDaily.Text = "Daily Sales";
            btnDaily.UseVisualStyleBackColor = false;
            btnDaily.Click += btnDaily_Click;
            //
            // btnMonthly
            //
            btnMonthly.BackColor = Color.White;
            btnMonthly.Cursor = Cursors.Hand;
            btnMonthly.Dock = DockStyle.Fill;
            btnMonthly.FlatAppearance.BorderColor = Color.LightGray;
            btnMonthly.FlatStyle = FlatStyle.Flat;
            btnMonthly.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnMonthly.Margin = new Padding(6);
            btnMonthly.Name = "btnMonthly";
            btnMonthly.TabIndex = 4;
            btnMonthly.Text = "Monthly Sales";
            btnMonthly.UseVisualStyleBackColor = false;
            btnMonthly.Click += btnMonthly_Click;
            //
            // btnExit
            //
            btnExit.BackColor = Color.White;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Dock = DockStyle.Fill;
            btnExit.FlatAppearance.BorderColor = Color.LightGray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnExit.Margin = new Padding(6);
            btnExit.Name = "btnExit";
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            //
            // groupActivity
            //
            groupActivity.Controls.Add(lstActivity);
            groupActivity.Dock = DockStyle.Fill;
            groupActivity.Location = new Point(3, 374);
            groupActivity.Name = "groupActivity";
            groupActivity.Padding = new Padding(8);
            groupActivity.Size = new Size(878, 178);
            groupActivity.TabIndex = 2;
            groupActivity.TabStop = false;
            groupActivity.Text = "Recent activity";
            //
            // lstActivity
            //
            lstActivity.Dock = DockStyle.Fill;
            lstActivity.Font = new Font("Consolas", 9F);
            lstActivity.FormattingEnabled = true;
            lstActivity.IntegralHeight = false;
            lstActivity.Name = "lstActivity";
            lstActivity.TabIndex = 0;
            //
            // refreshTimer  (refreshes the dashboard every 5 seconds)
            //
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(884, 661);
            Controls.Add(tableBody);
            Controls.Add(statusStrip);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(820, 640);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SmallBizTrack - Sari-Sari Store";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private TableLayoutPanel tableBody;
        private TableLayoutPanel tableCards;
        private Panel cardSales;
        private Label lblSales;
        private Label lblSalesTitle;
        private Panel cardProfit;
        private Label lblProfit;
        private Label lblProfitTitle;
        private Panel cardUtang;
        private Label lblUtang;
        private Label lblUtangTitle;
        private Panel cardLow;
        private Label lblLow;
        private Label lblLowTitle;
        private TableLayoutPanel tableNav;
        private Button btnCashier;
        private Button btnProducts;
        private Button btnUtang;
        private Button btnDaily;
        private Button btnMonthly;
        private Button btnExit;
        private GroupBox groupActivity;
        private ListBox lstActivity;
        private System.Windows.Forms.Timer refreshTimer;
    }
}
