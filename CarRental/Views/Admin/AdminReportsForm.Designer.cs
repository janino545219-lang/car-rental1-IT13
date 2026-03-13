using System.Windows.Forms.DataVisualization.Charting;

namespace CarRental.Views.Admin
{
    partial class AdminReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        // ── Summary card labels ────────────────────────────────────────────
        private System.Windows.Forms.Label lblTotalCars, lblAvailableCars, lblRentedCars;
        private System.Windows.Forms.Label lblTotalCustomers, lblActiveRentals, lblTotalRevenue;
        private System.Windows.Forms.Label lblPendingMaintenance, lblTotalMechanics;
        private System.Windows.Forms.Label lblRefreshed;

        // ── Toolbar controls ───────────────────────────────────────────────
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnViewGraphs;
        private System.Windows.Forms.Button btnViewTables;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.NumericUpDown nudTopRows;

        // ── View panels ────────────────────────────────────────────────────
        private System.Windows.Forms.Panel pnlGraphs;
        private System.Windows.Forms.Panel pnlTables;

        // ── Charts ─────────────────────────────────────────────────────────
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCarStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPayMethod;

        // ── Grids ──────────────────────────────────────────────────────────
        private System.Windows.Forms.DataGridView dgvRentals;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridView dgvMaintenance;

        private void InitializeComponent()
        {
            // ── HEADER ─────────────────────────────────────────────────────
            var pnlHeader = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 60,
                BackColor = System.Drawing.Color.FromArgb(31, 31, 31)
            };
            var lblTitle = new System.Windows.Forms.Label
            {
                Text = "Admin Reports & Overview",
                Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 16)
            };
            this.btnRefresh = new System.Windows.Forms.Button
            {
                Text = "⟳  Refresh",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.FromArgb(0, 120, 215),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Size = new System.Drawing.Size(110, 32),
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblRefreshed = new System.Windows.Forms.Label
            {
                Text = "",
                Font = new System.Drawing.Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.FromArgb(180, 180, 180),
                AutoSize = true
            };
            pnlHeader.Controls.AddRange(new System.Windows.Forms.Control[]
                { lblTitle, this.btnRefresh, this.lblRefreshed });
            pnlHeader.SizeChanged += (s, e) =>
            {
                this.btnRefresh.Location = new System.Drawing.Point(pnlHeader.Width - 130, 14);
                this.lblRefreshed.Location = new System.Drawing.Point(pnlHeader.Width - 310, 22);
            };

            // ── FILTER BAR ─────────────────────────────────────────────────
            var pnlFilter = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 48,
                BackColor = System.Drawing.Color.FromArgb(245, 246, 250),
            };

            // Toggle buttons
            this.btnViewGraphs = MakeToggleBtn("📊  Graphs", true);
            this.btnViewGraphs.Click += new System.EventHandler(this.btnViewGraphs_Click);
            this.btnViewTables = MakeToggleBtn("📋  Tables", false);
            this.btnViewTables.Click += new System.EventHandler(this.btnViewTables_Click);

            // Separator label
            var lblFrom = new System.Windows.Forms.Label
            {
                Text = "From:",
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(55, 65, 80)
            };
            var lblTo = new System.Windows.Forms.Label
            {
                Text = "To:",
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(55, 65, 80)
            };

            this.dtpFrom = new System.Windows.Forms.DateTimePicker
            { Format = System.Windows.Forms.DateTimePickerFormat.Short, Width = 105 };
            this.dtpTo = new System.Windows.Forms.DateTimePicker
            { Format = System.Windows.Forms.DateTimePickerFormat.Short, Width = 105 };

            this.btnApplyFilter = new System.Windows.Forms.Button
            {
                Text = "Apply",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.FromArgb(22, 160, 133),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Size = new System.Drawing.Size(72, 28),
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            this.btnApplyFilter.FlatAppearance.BorderSize = 0;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);

            // Top-rows spinner (Tables view)
            var lblTop = new System.Windows.Forms.Label
            {
                Text = "Show:",
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(55, 65, 80)
            };
            this.nudTopRows = new System.Windows.Forms.NumericUpDown
            {
                Minimum = 5,
                Maximum = 100,
                Value = 10,
                Width = 55,
                Font = new System.Drawing.Font("Segoe UI", 9F),
                TextAlign = System.Windows.Forms.HorizontalAlignment.Center
            };
            var lblRows = new System.Windows.Forms.Label
            {
                Text = "rows",
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.FromArgb(80, 80, 80)
            };

            // Layout filter bar manually
            int fx = 12, fy = 10;
            void Place(System.Windows.Forms.Control c, int w = -1)
            {
                if (w > 0) c.Width = w;
                c.Location = new System.Drawing.Point(fx, fy + (28 - c.Height) / 2);
                pnlFilter.Controls.Add(c);
                fx += c.Width + 8;
            }

            this.btnViewGraphs.Height = 28;
            this.btnViewTables.Height = 28;
            Place(this.btnViewGraphs, 110);
            Place(this.btnViewTables, 110);
            fx += 16; // spacer
            Place(lblFrom);
            this.dtpFrom.Height = 24; Place(this.dtpFrom);
            Place(lblTo);
            this.dtpTo.Height = 24; Place(this.dtpTo);
            Place(this.btnApplyFilter);
            fx += 24; // spacer
            Place(lblTop);
            Place(this.nudTopRows);
            Place(lblRows);

            // ── SCROLLABLE BODY ────────────────────────────────────────────
            var scroll = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                AutoScroll = true,
                BackColor = System.Drawing.Color.FromArgb(240, 242, 245),
                Padding = new System.Windows.Forms.Padding(14, 12, 14, 12)
            };

            int sy = 10;

            // ── CARDS ──────────────────────────────────────────────────────
            var pnlCards = new System.Windows.Forms.Panel
            {
                Height = 170,
                BackColor = System.Drawing.Color.White
            };
            BuildCards(pnlCards);
            pnlCards.Location = new System.Drawing.Point(0, sy);
            scroll.Controls.Add(pnlCards);
            sy += pnlCards.Height + 14;

            // ── GRAPHS PANEL ───────────────────────────────────────────────
            this.pnlGraphs = new System.Windows.Forms.Panel
            {
                Height = 300,
                BackColor = System.Drawing.Color.Transparent,
                Visible = true
            };
            BuildChartsRow(this.pnlGraphs);
            this.pnlGraphs.Location = new System.Drawing.Point(0, sy);
            scroll.Controls.Add(this.pnlGraphs);

            // ── TABLES PANEL ───────────────────────────────────────────────
            this.pnlTables = new System.Windows.Forms.Panel
            {
                BackColor = System.Drawing.Color.Transparent,
                Visible = false
            };
            BuildTablesPanel(this.pnlTables);
            this.pnlTables.Location = new System.Drawing.Point(0, sy);
            scroll.Controls.Add(this.pnlTables);

            // Both panels occupy the same y position; only one visible at a time
            // Resize handler
            scroll.SizeChanged += (s, e) =>
            {
                int w = scroll.ClientSize.Width - 2;
                pnlCards.Width = w;
                this.pnlGraphs.Width = w;
                this.pnlTables.Width = w;
                LayoutChartsRow(this.pnlGraphs);
                LayoutTablesPanel(this.pnlTables);
            };

            // ── FORM ───────────────────────────────────────────────────────
            this.Text = "Admin Reports - Car Rental System";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(1140, 860);
            this.MinimumSize = new System.Drawing.Size(960, 720);
            this.Controls.Add(scroll);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlHeader);
            this.Load += new System.EventHandler(this.AdminReportsForm_Load);
        }

        // ── Toggle button factory ─────────────────────────────────────────
        private System.Windows.Forms.Button MakeToggleBtn(string text, bool active)
        {
            var btn = new System.Windows.Forms.Button
            {
                Text = text,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                BackColor = active
                    ? System.Drawing.Color.FromArgb(0, 120, 215)
                    : System.Drawing.Color.FromArgb(55, 65, 80),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Cursor = System.Windows.Forms.Cursors.Hand,
                Height = 28
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ── Cards builder ─────────────────────────────────────────────────
        private void BuildCards(System.Windows.Forms.Panel parent)
        {
            this.lblTotalCars = new System.Windows.Forms.Label();
            this.lblAvailableCars = new System.Windows.Forms.Label();
            this.lblRentedCars = new System.Windows.Forms.Label();
            this.lblTotalCustomers = new System.Windows.Forms.Label();
            this.lblActiveRentals = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblPendingMaintenance = new System.Windows.Forms.Label();
            this.lblTotalMechanics = new System.Windows.Forms.Label();

            // Title label
            var hdr = new System.Windows.Forms.Label
            {
                Text = "Quick Summary",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(40, 40, 40),
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 30
            };
            parent.Controls.Add(hdr);

            var cards = new (System.Windows.Forms.Label V, string Title, System.Drawing.Color Bg)[]
            {
                (lblTotalCars,          "Total Cars",     System.Drawing.Color.FromArgb(52,  152, 219)),
                (lblAvailableCars,      "Available",      System.Drawing.Color.FromArgb(39,  174,  96)),
                (lblRentedCars,         "Rented",         System.Drawing.Color.FromArgb(230, 126,  34)),
                (lblTotalCustomers,     "Customers",      System.Drawing.Color.FromArgb(155,  89, 182)),
                (lblActiveRentals,      "Active Rentals", System.Drawing.Color.FromArgb(52,   73,  94)),
                (lblTotalRevenue,       "Total Revenue",  System.Drawing.Color.FromArgb(22,  160, 133)),
                (lblPendingMaintenance, "In Maintenance", System.Drawing.Color.FromArgb(192,  57,  43)),
                (lblTotalMechanics,     "Mechanics",      System.Drawing.Color.FromArgb(44,   62,  80)),
            };

            int cx = 10, cy = 36, cardW = 150, cardH = 105, gap = 10;
            foreach (var c in cards)
            {
                var pnl = new System.Windows.Forms.Panel
                { Location = new System.Drawing.Point(cx, cy), Size = new System.Drawing.Size(cardW, cardH), BackColor = c.Bg };
                var t = new System.Windows.Forms.Label
                {
                    Text = c.Title,
                    Font = new System.Drawing.Font("Segoe UI", 8.5F),
                    ForeColor = System.Drawing.Color.FromArgb(210, 210, 210),
                    Location = new System.Drawing.Point(8, 8),
                    Size = new System.Drawing.Size(cardW - 16, 20)
                };
                c.V.Text = "—";
                c.V.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
                c.V.ForeColor = System.Drawing.Color.White;
                c.V.Location = new System.Drawing.Point(8, 30);
                c.V.Size = new System.Drawing.Size(cardW - 16, 65);
                c.V.AutoEllipsis = true;
                pnl.Controls.Add(t); pnl.Controls.Add(c.V);
                parent.Controls.Add(pnl);
                cx += cardW + gap;
            }
        }

        // ── Charts row ────────────────────────────────────────────────────
        private void BuildChartsRow(System.Windows.Forms.Panel parent)
        {
            this.chartRevenue = MakeChart();
            this.chartCarStatus = MakeChart();
            this.chartPayMethod = MakeChart();

            parent.Controls.Add(MakeChartPanel("📈  Daily Revenue (Last 7 Days)", this.chartRevenue));
            parent.Controls.Add(MakeChartPanel("🚗  Car Status Breakdown", this.chartCarStatus));
            parent.Controls.Add(MakeChartPanel("💳  Payment Methods", this.chartPayMethod));

            LayoutChartsRow(parent);
        }

        private void LayoutChartsRow(System.Windows.Forms.Panel parent)
        {
            int n = parent.Controls.Count;
            if (n == 0) return;
            int gap = 10, w = (parent.Width - gap * (n - 1)) / n, x = 0;
            foreach (System.Windows.Forms.Control c in parent.Controls)
            {
                c.Location = new System.Drawing.Point(x, 0);
                c.Size = new System.Drawing.Size(w, parent.Height);
                x += w + gap;
            }
        }

        private System.Windows.Forms.Panel MakeChartPanel(string title,
            System.Windows.Forms.DataVisualization.Charting.Chart chart)
        {
            var pnl = new System.Windows.Forms.Panel { BackColor = System.Drawing.Color.White };
            var lbl = new System.Windows.Forms.Label
            {
                Text = title,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(40, 40, 40),
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 30,
                Padding = new System.Windows.Forms.Padding(8, 6, 0, 0)
            };
            chart.Dock = System.Windows.Forms.DockStyle.Fill;
            pnl.Controls.Add(chart);
            pnl.Controls.Add(lbl);
            return pnl;
        }

        private System.Windows.Forms.DataVisualization.Charting.Chart MakeChart()
        {
            var chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart.ChartAreas.Add(new ChartArea { BackColor = System.Drawing.Color.White });
            chart.Legends.Add(new Legend
            {
                Docking = Docking.Bottom,
                Alignment = System.Drawing.StringAlignment.Center,
                Font = new System.Drawing.Font("Segoe UI", 7.5f),
                IsEquallySpacedItems = true,
                BackColor = System.Drawing.Color.Transparent
            });
            chart.BackColor = System.Drawing.Color.White;
            chart.BorderlineColor = System.Drawing.Color.FromArgb(220, 220, 220);
            chart.BorderlineDashStyle = ChartDashStyle.Solid;
            chart.BorderlineWidth = 1;
            return chart;
        }

        // ── Tables panel ──────────────────────────────────────────────────
        private void BuildTablesPanel(System.Windows.Forms.Panel parent)
        {
            this.dgvRentals = MakeGrid();
            this.dgvPayments = MakeGrid();
            this.dgvMaintenance = MakeGrid();

            var sections = new (string Title, System.Windows.Forms.DataGridView Grid)[]
            {
                ("Recent Rentals",      this.dgvRentals),
                ("Recent Payments",     this.dgvPayments),
                ("Recent Maintenance",  this.dgvMaintenance),
            };

            int sy = 0;
            foreach (var s in sections)
            {
                var pnl = new System.Windows.Forms.Panel
                { Height = 240, BackColor = System.Drawing.Color.White };
                var lbl = new System.Windows.Forms.Label
                {
                    Text = s.Title,
                    Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(40, 40, 40),
                    Dock = System.Windows.Forms.DockStyle.Top,
                    Height = 32,
                    Padding = new System.Windows.Forms.Padding(8, 6, 0, 0)
                };
                pnl.Controls.Add(s.Grid);
                pnl.Controls.Add(lbl);
                pnl.Location = new System.Drawing.Point(0, sy);
                parent.Controls.Add(pnl);
                sy += pnl.Height + 14;
            }
            parent.Height = sy;
        }

        private void LayoutTablesPanel(System.Windows.Forms.Panel parent)
        {
            foreach (System.Windows.Forms.Control c in parent.Controls)
                c.Width = parent.Width;
        }

        private System.Windows.Forms.DataGridView MakeGrid()
        {
            var dgv = new System.Windows.Forms.DataGridView
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = System.Drawing.Color.White,
                BorderStyle = System.Windows.Forms.BorderStyle.None,
                Font = new System.Drawing.Font("Segoe UI", 8.5F),
                ColumnHeadersHeight = 32
            };
            dgv.RowTemplate.Height = 28;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
            dgv.GridColor = System.Drawing.Color.FromArgb(220, 220, 220);
            return dgv;
        }
    }
}