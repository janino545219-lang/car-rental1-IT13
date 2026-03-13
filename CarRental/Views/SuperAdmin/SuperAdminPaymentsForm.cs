using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRental
{
    public partial class SuperAdminPaymentsForm : Form
    {
        private readonly string _cs =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;TrustServerCertificate=True";

        private DataGridView dgv;
        private TextBox txtSearch;
        private Label lblTotal, lblTotalRevenue;
        private Button btnRefresh;
        private ComboBox cmbStatus, cmbMethod;
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnFilter;
        private DataTable _fullData;

        public SuperAdminPaymentsForm()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Payments";
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // ── Title bar ──────────────────────────────────────────────────
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(24, 0, 24, 0)
            };
            var lblTitle = new Label
            {
                Text = "💳  Payments",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 31, 31),
                AutoSize = true,
                Location = new Point(24, 14)
            };
            pnlTop.Controls.Add(lblTitle);

            // ── Filter bar ─────────────────────────────────────────────────
            var pnlFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.White,
                Padding = new Padding(24, 0, 24, 0)
            };

            int fx = 24, fy = 12;
            void PF(Control c, int w)
            {
                c.Width = w; c.Height = 28;
                c.Location = new Point(fx, fy);
                pnlFilter.Controls.Add(c);
                fx += w + 8;
            }

            txtSearch = new TextBox { PlaceholderText = "🔍  Search name / plate...", BorderStyle = BorderStyle.FixedSingle };
            PF(txtSearch, 200);
            txtSearch.TextChanged += (s, e) => ApplyFilter();

            cmbStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "All Status", "Completed", "Pending", "Failed" });
            cmbStatus.SelectedIndex = 0;
            PF(cmbStatus, 130);
            cmbStatus.SelectedIndexChanged += (s, e) => ApplyFilter();

            cmbMethod = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMethod.Items.AddRange(new object[] { "All Methods", "Cash", "GCash", "Credit Card", "Debit Card" });
            cmbMethod.SelectedIndex = 0;
            PF(cmbMethod, 130);
            cmbMethod.SelectedIndexChanged += (s, e) => ApplyFilter();

            fx += 8;
            var lblFrom = new Label { Text = "From:", AutoSize = true, Location = new Point(fx, fy + 5) };
            pnlFilter.Controls.Add(lblFrom); fx += lblFrom.PreferredWidth + 4;
            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1), Width = 105, Height = 28, Location = new Point(fx, fy) };
            pnlFilter.Controls.Add(dtpFrom); fx += 113;
            var lblTo = new Label { Text = "To:", AutoSize = true, Location = new Point(fx, fy + 5) };
            pnlFilter.Controls.Add(lblTo); fx += lblTo.PreferredWidth + 4;
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today, Width = 105, Height = 28, Location = new Point(fx, fy) };
            pnlFilter.Controls.Add(dtpTo); fx += 113;

            btnFilter = new Button
            {
                Text = "Apply",
                Width = 72,
                Height = 28,
                Location = new Point(fx, fy),
                BackColor = Color.FromArgb(22, 160, 133),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.Click += (s, e) => LoadData();
            pnlFilter.Controls.Add(btnFilter);

            btnRefresh = new Button
            {
                Text = "⟳  Refresh",
                Width = 100,
                Height = 28,
                Location = new Point(fx + 80, fy),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => { txtSearch.Clear(); cmbStatus.SelectedIndex = 0; cmbMethod.SelectedIndex = 0; LoadData(); };
            pnlFilter.Controls.Add(btnRefresh);

            // ── Bottom status bar ──────────────────────────────────────────
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.White,
                Padding = new Padding(24, 0, 24, 0)
            };
            lblTotal = new Label { Text = "Records: 0", AutoSize = true, Location = new Point(24, 12), Font = new Font("Segoe UI", 9f), ForeColor = Color.DimGray };
            lblTotalRevenue = new Label { Text = "Total Revenue: ₱0", AutoSize = true, Location = new Point(200, 12), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(22, 160, 133) };
            pnlBottom.Controls.AddRange(new Control[] { lblTotal, lblTotalRevenue });

            // ── Grid ───────────────────────────────────────────────────────
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9f),
                ColumnHeadersHeight = 36,
                GridColor = Color.FromArgb(220, 220, 220)
            };
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 31, 31);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
            dgv.CellFormatting += Dgv_CellFormatting;

            this.Controls.Add(dgv);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlTop);
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new SqlConnection(_cs))
                using (var adapter = new SqlDataAdapter(@"
                    SELECT
                        p.PaymentID    AS [ID],
                        p.CustomerName AS [Customer],
                        p.PlateNumber  AS [Plate],
                        p.TotalAmount  AS [Total (₱)],
                        p.PaymentMethod AS [Method],
                        p.AmountPaid   AS [Paid (₱)],
                        p.ChangeAmount AS [Change (₱)],
                        p.ReferenceNumber AS [Reference #],
                        p.PaymentStatus AS [Status],
                        CONVERT(varchar,p.PaymentDate,101) AS [Date]
                    FROM Payments p
                    WHERE p.PaymentDate >= @from AND p.PaymentDate <= @to
                    ORDER BY p.PaymentID DESC", conn))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
                    adapter.SelectCommand.Parameters.AddWithValue("@to", dtpTo.Value.Date.AddDays(1).AddSeconds(-1));
                    _fullData = new DataTable();
                    adapter.Fill(_fullData);
                    ApplyFilter();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payments:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            if (_fullData == null) return;
            var view = _fullData.DefaultView;
            string q = txtSearch.Text.Trim().ToLower();
            string status = cmbStatus.SelectedItem?.ToString();
            string method = cmbMethod.SelectedItem?.ToString();

            string filter = "";
            if (!string.IsNullOrEmpty(q))
                filter += $"(CONVERT(Customer, System.String) LIKE '%{q}%' OR CONVERT(Plate, System.String) LIKE '%{q}%')";
            if (status != "All Status")
                filter += (filter.Length > 0 ? " AND " : "") + $"Status = '{status}'";
            if (method != "All Methods")
                filter += (filter.Length > 0 ? " AND " : "") + $"Method = '{method}'";

            view.RowFilter = filter;
            var dt = view.ToTable();
            dgv.DataSource = dt;
            dgv.ClearSelection();
            StyleColumns();

            int count = dt.Rows.Count;
            lblTotal.Text = $"Records: {count}";

            decimal total = 0;
            foreach (DataRow r in dt.Rows)
                if (r["Status"]?.ToString() == "Completed")
                    decimal.TryParse(r["Paid (₱)"]?.ToString(), out decimal v);
            // recalc properly
            total = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (r["Status"]?.ToString() == "Completed" &&
                    decimal.TryParse(r["Paid (₱)"]?.ToString(), out decimal v))
                    total += v;
            }
            lblTotalRevenue.Text = $"Total Collected: ₱{total:N2}";
        }

        private void StyleColumns()
        {
            if (dgv.Columns.Count == 0) return;
            void W(string c, int fw) { if (dgv.Columns.Contains(c)) dgv.Columns[c].FillWeight = fw; }
            W("ID", 25); W("Customer", 90); W("Plate", 55); W("Total (₱)", 60);
            W("Method", 60); W("Paid (₱)", 60); W("Change (₱)", 55);
            W("Reference #", 80); W("Status", 55); W("Date", 65);
        }

        private void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Columns.Count == 0 || e.RowIndex < 0) return;
            if (!dgv.Columns.Contains("Status")) return;
            if (e.ColumnIndex != dgv.Columns["Status"].Index) return;
            switch (e.Value?.ToString())
            {
                case "Completed":
                    e.CellStyle.ForeColor = Color.FromArgb(20, 130, 60);
                    e.CellStyle.BackColor = Color.FromArgb(225, 250, 235);
                    e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    break;
                case "Pending":
                    e.CellStyle.ForeColor = Color.FromArgb(160, 80, 0);
                    e.CellStyle.BackColor = Color.FromArgb(255, 243, 220);
                    e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    break;
                case "Failed":
                    e.CellStyle.ForeColor = Color.FromArgb(180, 30, 30);
                    e.CellStyle.BackColor = Color.FromArgb(255, 235, 235);
                    e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    break;
            }
        }
    }
}