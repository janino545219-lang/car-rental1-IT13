namespace CarRental
{
    partial class RentalPriceForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dgvCars;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.GroupBox grpEditPrice;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.Label lblMaker;
        private System.Windows.Forms.TextBox txtMaker;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label lblNewPrice;
        private System.Windows.Forms.TextBox txtNewPrice;
        private System.Windows.Forms.Button btnSavePrice;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.dgvCars = new System.Windows.Forms.DataGridView();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.grpEditPrice = new System.Windows.Forms.GroupBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.lblMaker = new System.Windows.Forms.Label();
            this.txtMaker = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.lblNewPrice = new System.Windows.Forms.Label();
            this.txtNewPrice = new System.Windows.Forms.TextBox();
            this.btnSavePrice = new System.Windows.Forms.Button();

            // ── pnlHeader ──────────────────────────────────────────────────────
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 60;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.Text = "💰  Rental Price Management";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 14);

            // ── pnlToolbar ─────────────────────────────────────────────────────
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Height = 70;
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(15, 12, 15, 8);

            this.lblSearch.Text = "Search:";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.Location = new System.Drawing.Point(15, 18);
            this.lblSearch.AutoSize = true;

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(75, 15);
            this.txtSearch.Size = new System.Drawing.Size(280, 26);
            this.txtSearch.PlaceholderText = "Search by plate, maker or model...";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.btnRefresh.Text = "↺  Refresh";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Location = new System.Drawing.Point(370, 13);
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblHint.Text = "💡 Click a row to edit its price, or double-click the Daily Price cell to edit inline.";
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblHint.Location = new System.Drawing.Point(15, 48);
            this.lblHint.AutoSize = true;

            this.pnlToolbar.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSearch, this.txtSearch, this.btnRefresh, this.lblHint
            });

            // ── pnlContent (holds grid + right panel) ──────────────────────────
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // ── pnlRight (right-side edit panel, fixed width) ──────────────────
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Width = 250;
            this.pnlRight.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // ── grpEditPrice ───────────────────────────────────────────────────
            this.grpEditPrice.Text = "Edit Daily Price";
            this.grpEditPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEditPrice.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEditPrice.Height = 340;
            this.grpEditPrice.BackColor = System.Drawing.Color.White;
            this.grpEditPrice.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // Helper to add label+textbox rows inside grpEditPrice
            int ty = 28;
            void AddRow(System.Windows.Forms.Label lbl, string labelText,
                        System.Windows.Forms.TextBox txt, bool readOnly = true,
                        bool highlight = false)
            {
                lbl.Text = labelText;
                lbl.Font = new System.Drawing.Font("Segoe UI", 8.5F,
                               highlight ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular);
                lbl.ForeColor = highlight
                               ? System.Drawing.Color.FromArgb(30, 100, 200)
                               : System.Drawing.Color.FromArgb(60, 60, 60);
                lbl.Location = new System.Drawing.Point(10, ty);
                lbl.Size = new System.Drawing.Size(210, 16);

                ty += 18;
                txt.Location = new System.Drawing.Point(10, ty);
                txt.Size = new System.Drawing.Size(210, 26);
                txt.Font = highlight
                               ? new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold)
                               : new System.Drawing.Font("Segoe UI", 9F);
                txt.ReadOnly = readOnly;
                txt.BackColor = readOnly
                               ? System.Drawing.Color.FromArgb(240, 240, 240)
                               : System.Drawing.Color.White;
                if (highlight) txt.BackColor = System.Drawing.Color.FromArgb(255, 255, 200);

                this.grpEditPrice.Controls.Add(lbl);
                this.grpEditPrice.Controls.Add(txt);
                ty += 44;
            }

            AddRow(this.lblPlate = new System.Windows.Forms.Label(),
                   "Plate Number:", this.txtPlateNumber = new System.Windows.Forms.TextBox());
            AddRow(this.lblMaker = new System.Windows.Forms.Label(),
                   "Maker:", this.txtMaker = new System.Windows.Forms.TextBox());
            AddRow(this.lblModel = new System.Windows.Forms.Label(),
                   "Model:", this.txtModel = new System.Windows.Forms.TextBox());
            AddRow(this.lblYear = new System.Windows.Forms.Label(),
                   "Year:", this.txtYear = new System.Windows.Forms.TextBox());
            AddRow(this.lblNewPrice = new System.Windows.Forms.Label(),
                   "New Daily Price ($):", this.txtNewPrice = new System.Windows.Forms.TextBox(),
                   readOnly: false, highlight: true);

            // ── btnSavePrice ───────────────────────────────────────────────────
            this.btnSavePrice.Text = "💾  Save Price";
            this.btnSavePrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSavePrice.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSavePrice.Height = 42;
            this.btnSavePrice.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSavePrice.ForeColor = System.Drawing.Color.White;
            this.btnSavePrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePrice.FlatAppearance.BorderSize = 0;
            this.btnSavePrice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePrice.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.btnSavePrice.Click += new System.EventHandler(this.btnSavePrice_Click);

            // Spacer panel between grpEditPrice and btnSavePrice
            var pnlSpacer = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 8,
                BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
            };

            this.pnlRight.Controls.Add(this.btnSavePrice);
            this.pnlRight.Controls.Add(pnlSpacer);
            this.pnlRight.Controls.Add(this.grpEditPrice);

            // ── dgvCars (fills remaining content area) ─────────────────────────
            this.dgvCars.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCars.AllowUserToAddRows = false;
            this.dgvCars.AllowUserToDeleteRows = false;
            this.dgvCars.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCars.MultiSelect = false;
            this.dgvCars.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCars.RowHeadersVisible = false;
            this.dgvCars.BackgroundColor = System.Drawing.Color.White;
            this.dgvCars.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCars.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvCars.RowTemplate.Height = 30;
            this.dgvCars.ColumnHeadersHeight = 34;
            this.dgvCars.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            this.dgvCars.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCars.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvCars.EnableHeadersVisualStyles = false;
            this.dgvCars.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(248, 250, 255);
            this.dgvCars.GridColor = System.Drawing.Color.FromArgb(220, 220, 220);
            this.dgvCars.SelectionChanged += new System.EventHandler(this.dgvCars_SelectionChanged);
            this.dgvCars.CellEndEdit +=
                new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCars_CellEndEdit);

            this.pnlContent.Controls.Add(this.dgvCars);
            this.pnlContent.Controls.Add(this.pnlRight);

            // ── Form ───────────────────────────────────────────────────────────
            this.Text = "Rental Price Management";
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
            this.Load += new System.EventHandler(this.RentalPriceForm_Load);
        }
    }
}