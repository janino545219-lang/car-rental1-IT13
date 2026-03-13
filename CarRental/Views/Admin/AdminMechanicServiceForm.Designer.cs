namespace CarRental.Views.Admin
{
    partial class AdminMechanicServiceForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblLastRefresh = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabAll = new System.Windows.Forms.TabPage();
            this.tabInProgress = new System.Windows.Forms.TabPage();
            this.tabCompleted = new System.Windows.Forms.TabPage();
            this.dgvMaintenance = new System.Windows.Forms.DataGridView();

            // ── pnlHeader ─────────────────────────────────────────────
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 60;
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Text = "🔧  Mechanic Service — Maintenance Overview";

            // ── pnlToolbar ────────────────────────────────────────────
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Height = 50;
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);

            this.lblSearch.Text = "🔍  Search:";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.Location = new System.Drawing.Point(12, 16);
            this.lblSearch.Size = new System.Drawing.Size(65, 20);
            this.lblSearch.AutoSize = true;

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(80, 13);
            this.txtSearch.Size = new System.Drawing.Size(260, 26);
            this.txtSearch.PlaceholderText = "Search by plate, car, mechanic, type...";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.btnRefresh.Text = "↺  Refresh";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Location = new System.Drawing.Point(355, 10);
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblCount.Location = new System.Drawing.Point(470, 16);
            this.lblCount.AutoSize = true;
            this.lblCount.Text = "Total records: 0";

            this.lblLastRefresh.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLastRefresh.ForeColor = System.Drawing.Color.FromArgb(130, 130, 130);
            this.lblLastRefresh.AutoSize = true;
            this.lblLastRefresh.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.lblLastRefresh.Text = "Last refreshed: --";

            this.pnlToolbar.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSearch, this.txtSearch, this.btnRefresh,
                this.lblCount, this.lblLastRefresh
            });

            // ── TabControl ────────────────────────────────────────────
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);

            // Tab: All
            this.tabAll.Text = "  All Maintenance  ";
            this.tabAll.Padding = new System.Windows.Forms.Padding(5);

            // Tab: In Progress
            this.tabInProgress.Text = "  🔄 In Progress  ";
            this.tabInProgress.BackColor = System.Drawing.Color.FromArgb(255, 248, 220);
            this.tabInProgress.Padding = new System.Windows.Forms.Padding(5);

            // Tab: Completed
            this.tabCompleted.Text = "  ✅ Completed  ";
            this.tabCompleted.BackColor = System.Drawing.Color.FromArgb(220, 255, 220);
            this.tabCompleted.Padding = new System.Windows.Forms.Padding(5);

            this.tabControl.Controls.Add(this.tabAll);
            this.tabControl.Controls.Add(this.tabInProgress);
            this.tabControl.Controls.Add(this.tabCompleted);

            // ── DataGridView (shared, lives on tabAll by default) ─────
            this.dgvMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMaintenance.ReadOnly = true;
            this.dgvMaintenance.AllowUserToAddRows = false;
            this.dgvMaintenance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaintenance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaintenance.RowHeadersVisible = false;
            this.dgvMaintenance.BackgroundColor = System.Drawing.Color.White;
            this.dgvMaintenance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMaintenance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvMaintenance.RowTemplate.Height = 28;
            this.dgvMaintenance.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            this.dgvMaintenance.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMaintenance.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvMaintenance.ColumnHeadersHeight = 32;
            this.dgvMaintenance.EnableHeadersVisualStyles = false;
            this.dgvMaintenance.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);

            // Add grid to tabAll (it will be re-parented per tab via LoadData)
            this.tabAll.Controls.Add(this.dgvMaintenance);

            // ── Form ──────────────────────────────────────────────────
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Text = "Mechanic Service Overview - Admin";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
            this.Load += new System.EventHandler(this.AdminMechanicServiceForm_Load);

            // Move grid into the correct tab when tab changes
            this.tabControl.SelectedIndexChanged += (s, e) => {
                this.dgvMaintenance.Parent?.Controls.Remove(this.dgvMaintenance);
                this.tabControl.SelectedTab.Controls.Add(this.dgvMaintenance);
            };

            // Position lblLastRefresh to the right
            this.pnlToolbar.SizeChanged += (s, e) => {
                this.lblLastRefresh.Location = new System.Drawing.Point(
                    this.pnlToolbar.Width - this.lblLastRefresh.Width - 12, 18);
            };
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblLastRefresh;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabAll;
        private System.Windows.Forms.TabPage tabInProgress;
        private System.Windows.Forms.TabPage tabCompleted;
        private System.Windows.Forms.DataGridView dgvMaintenance;
    }
}