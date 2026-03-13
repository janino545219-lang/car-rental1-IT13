using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.SqlClient;

namespace CarRental.Views.Admin
{
    public partial class AdminReportsForm : Form
    {
        private readonly string _connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;TrustServerCertificate=True";

        private bool _showingGraphs = true;

        public AdminReportsForm()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────────────────────────
        // LOAD
        // ─────────────────────────────────────────────────────────────────────
        private void AdminReportsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-6);
            dtpTo.Value = DateTime.Today;
            ShowGraphsView();
            LoadAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadAll();

        private void LoadAll()
        {
            try
            {
                LoadSummaryCards();
                if (_showingGraphs) LoadCharts();
                else LoadTables();
                lblRefreshed.Text = "Last refreshed: " + DateTime.Now.ToString("hh:mm:ss tt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report data:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TOGGLE
        // ─────────────────────────────────────────────────────────────────────
        private void btnViewGraphs_Click(object sender, EventArgs e)
        {
            if (_showingGraphs) return;
            _showingGraphs = true;
            ShowGraphsView();
            LoadCharts();
        }

        private void btnViewTables_Click(object sender, EventArgs e)
        {
            if (!_showingGraphs) return;
            _showingGraphs = false;
            ShowTablesView();
            LoadTables();
        }

        private void ShowGraphsView()
        {
            pnlGraphs.Visible = true;
            pnlTables.Visible = false;
            UpdateToggleStyle();
        }

        private void ShowTablesView()
        {
            pnlGraphs.Visible = false;
            pnlTables.Visible = true;
            UpdateToggleStyle();
        }

        private void UpdateToggleStyle()
        {
            btnViewGraphs.BackColor = _showingGraphs
                ? Color.FromArgb(0, 120, 215)
                : Color.FromArgb(55, 65, 80);
            btnViewTables.BackColor = _showingGraphs
                ? Color.FromArgb(55, 65, 80)
                : Color.FromArgb(0, 120, 215);
        }

        // ─────────────────────────────────────────────────────────────────────
        // FILTER
        // ─────────────────────────────────────────────────────────────────────
        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("'From' date cannot be after 'To' date.", "Invalid Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadAll();
        }

        private DateTime FilterFrom => dtpFrom.Value.Date;
        private DateTime FilterTo => dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

        // ─────────────────────────────────────────────────────────────────────
        // SUMMARY CARDS
        // ─────────────────────────────────────────────────────────────────────
        private void LoadSummaryCards()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                lblTotalCars.Text = Scalar(conn, "SELECT COUNT(*) FROM Cars").ToString();
                lblAvailableCars.Text = Scalar(conn, "SELECT COUNT(*) FROM Cars WHERE Status='Available'").ToString();
                lblRentedCars.Text = Scalar(conn, "SELECT COUNT(*) FROM Cars WHERE Status='Rented'").ToString();
                lblTotalCustomers.Text = Scalar(conn, "SELECT COUNT(*) FROM Customers").ToString();
                lblActiveRentals.Text = Scalar(conn, "SELECT COUNT(*) FROM Rentals WHERE RentalStatus='Active'").ToString();
                lblTotalMechanics.Text = Scalar(conn, "SELECT COUNT(*) FROM Mechanics").ToString();
                lblPendingMaintenance.Text = Scalar(conn, "SELECT COUNT(*) FROM CarMaintenance WHERE Status='In Progress'").ToString();
                var rev = Scalar(conn, "SELECT ISNULL(SUM(AmountPaid),0) FROM Payments WHERE PaymentStatus='Completed'");
                lblTotalRevenue.Text = "₱" + string.Format("{0:N0}", rev);
            }
        }

        private object Scalar(SqlConnection conn, string sql)
        {
            using (var cmd = new SqlCommand(sql, conn))
                return cmd.ExecuteScalar() ?? 0;
        }

        // ─────────────────────────────────────────────────────────────────────
        // CHARTS
        // ─────────────────────────────────────────────────────────────────────
        private void LoadCharts()
        {
            LoadRevenueChart();
            LoadCarStatusChart();
            LoadPaymentMethodChart();
        }

        // ── Chart 1: Daily Revenue – SplineArea (smooth S-curve) ─────────────
        private void LoadRevenueChart()
        {
            chartRevenue.Series.Clear();
            var area = chartRevenue.ChartAreas[0];
            area.BackColor = Color.White;
            area.AxisX.LabelStyle.Format = "MMM dd";
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisX.LineColor = Color.FromArgb(200, 200, 200);
            area.AxisY.LineColor = Color.FromArgb(200, 200, 200);
            area.AxisY.LabelStyle.Format = "₱#,0";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = 1;

            // Filled area (semi-transparent)
            var fillSeries = new Series("RevenueFill")
            {
                ChartType = SeriesChartType.SplineArea,
                Color = Color.FromArgb(60, 0, 122, 204),
                BorderWidth = 0,
                XValueType = ChartValueType.DateTime,
                IsVisibleInLegend = false,
                IsValueShownAsLabel = false,
            };
            fillSeries["LineTension"] = "0.7";

            // Smooth spline line on top with markers
            var lineSeries = new Series("Revenue")
            {
                ChartType = SeriesChartType.Spline,
                Color = Color.FromArgb(0, 122, 204),
                BorderWidth = 3,
                XValueType = ChartValueType.DateTime,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.FromArgb(0, 80, 160),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 9,
                MarkerColor = Color.White,
                MarkerBorderColor = Color.FromArgb(0, 122, 204),
                MarkerBorderWidth = 2,
                LegendText = "Daily Revenue",
            };
            lineSeries["LineTension"] = "0.7";
            lineSeries.LabelFormat = "₱#,0";

            // Build a complete day range so gaps show as 0 (makes the spline span properly)
            var revenueByDay = new System.Collections.Generic.Dictionary<DateTime, double>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    SELECT CAST(PaymentDate AS DATE) AS Day, SUM(AmountPaid) AS Total
                    FROM Payments
                    WHERE PaymentStatus='Completed'
                      AND PaymentDate >= @from AND PaymentDate <= @to
                    GROUP BY CAST(PaymentDate AS DATE)
                    ORDER BY Day", conn))
                {
                    cmd.Parameters.AddWithValue("@from", FilterFrom);
                    cmd.Parameters.AddWithValue("@to", FilterTo);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            revenueByDay[r.GetDateTime(0)] = Convert.ToDouble(r[1]);
                }
            }
            catch { }

            for (var d = FilterFrom; d <= FilterTo.Date; d = d.AddDays(1))
            {
                double val = revenueByDay.ContainsKey(d) ? revenueByDay[d] : 0;
                fillSeries.Points.AddXY(d, val);
                lineSeries.Points.AddXY(d, val);
            }

            chartRevenue.Series.Add(fillSeries);
            chartRevenue.Series.Add(lineSeries);
        }

        // ── Chart 2: Car Status – Doughnut ───────────────────────────────────
        private void LoadCarStatusChart()
        {
            chartCarStatus.Series.Clear();
            var series = new Series("CarStatus") { ChartType = SeriesChartType.Doughnut };
            series["DoughnutRadius"] = "55";
            series["PieLabelStyle"] = "Outside";
            series["PieDrawingStyle"] = "SoftEdge";

            var colors = new[]
            {
                Color.FromArgb(39, 174,  96),
                Color.FromArgb(230, 126, 34),
                Color.FromArgb(192,  57, 43),
                Color.FromArgb(52,  152, 219)
            };

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("SELECT Status, COUNT(*) FROM Cars GROUP BY Status", conn))
                {
                    conn.Open(); int ci = 0;
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            int idx = series.Points.AddXY(r.GetString(0), r.GetInt32(1));
                            series.Points[idx].Color = colors[ci++ % colors.Length];
                        }
                }
            }
            catch { }

            chartCarStatus.Series.Add(series);
            chartCarStatus.ChartAreas[0].BackColor = Color.White;
        }

        // ── Chart 4: Payment Method – Pie ────────────────────────────────────
        private void LoadPaymentMethodChart()
        {
            chartPayMethod.Series.Clear();
            var series = new Series("PayMethod") { ChartType = SeriesChartType.Pie };
            series["PieLabelStyle"] = "Outside";
            series["PieDrawingStyle"] = "SoftEdge";

            var colors = new[]
            {
                Color.FromArgb(22, 160, 133),
                Color.FromArgb(52,  73,  94),
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(230, 126, 34)
            };

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    SELECT PaymentMethod, COUNT(*) AS Cnt
                    FROM Payments
                    WHERE PaymentDate >= @from AND PaymentDate <= @to
                    GROUP BY PaymentMethod ORDER BY Cnt DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@from", FilterFrom);
                    cmd.Parameters.AddWithValue("@to", FilterTo);
                    conn.Open(); int ci = 0;
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            int idx = series.Points.AddXY(r.GetString(0), r.GetInt32(1));
                            series.Points[idx].Color = colors[ci++ % colors.Length];
                        }
                }
            }
            catch { }

            chartPayMethod.Series.Add(series);
            chartPayMethod.ChartAreas[0].BackColor = Color.White;
        }

        // ─────────────────────────────────────────────────────────────────────
        // TABLES
        // ─────────────────────────────────────────────────────────────────────
        private void LoadTables()
        {
            LoadRecentRentals();
            LoadRecentPayments();
            LoadRecentMaintenance();
        }

        private void LoadRecentRentals()
        {
            int top = (int)nudTopRows.Value;
            using (var conn = new SqlConnection(_connectionString))
            using (var adapter = new SqlDataAdapter($@"
                SELECT TOP {top}
                    r.RentalID AS ID,
                    c.FirstName + ' ' + c.LastName AS Customer,
                    ca.PlateNumber AS Plate,
                    ca.CarMaker + ' ' + ca.CarModel AS Car,
                    CONVERT(varchar,r.StartDate,101) AS Start,
                    CONVERT(varchar,r.EndDate,101) AS [End],
                    DATEDIFF(day,r.StartDate,r.EndDate) AS Days,
                    r.TotalCost AS [Total Cost],
                    r.RentalStatus AS Status
                FROM Rentals r
                JOIN Customers c ON r.CustomerID=c.CustomerID
                JOIN Cars ca ON r.CarID=ca.CarID
                WHERE r.StartDate >= @from AND r.StartDate <= @to
                ORDER BY r.RentalID DESC", conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@from", FilterFrom);
                adapter.SelectCommand.Parameters.AddWithValue("@to", FilterTo);
                var dt = new DataTable(); adapter.Fill(dt);
                dgvRentals.DataSource = dt; dgvRentals.ClearSelection();
            }
        }

        private void LoadRecentPayments()
        {
            int top = (int)nudTopRows.Value;
            using (var conn = new SqlConnection(_connectionString))
            using (var adapter = new SqlDataAdapter($@"
                SELECT TOP {top}
                    p.PaymentID AS ID,
                    c.FirstName + ' ' + c.LastName AS Customer,
                    ca.PlateNumber AS Plate,
                    p.TotalAmount AS Total,
                    p.PaymentMethod AS Method,
                    p.AmountPaid AS Paid,
                    p.PaymentStatus AS Status,
                    CONVERT(varchar,p.PaymentDate,101) AS Date
                FROM Payments p
                JOIN Rentals r ON p.RentalID=r.RentalID
                JOIN Customers c ON r.CustomerID=c.CustomerID
                JOIN Cars ca ON r.CarID=ca.CarID
                WHERE p.PaymentDate >= @from AND p.PaymentDate <= @to
                ORDER BY p.PaymentID DESC", conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@from", FilterFrom);
                adapter.SelectCommand.Parameters.AddWithValue("@to", FilterTo);
                var dt = new DataTable(); adapter.Fill(dt);
                dgvPayments.DataSource = dt; dgvPayments.ClearSelection();
            }
        }

        private void LoadRecentMaintenance()
        {
            int top = (int)nudTopRows.Value;
            using (var conn = new SqlConnection(_connectionString))
            using (var adapter = new SqlDataAdapter($@"
                SELECT TOP {top}
                    m.MaintenanceID AS ID,
                    ca.PlateNumber AS Plate,
                    ca.CarMaker + ' ' + ca.CarModel AS Car,
                    m.MaintenanceType AS Type,
                    m.Status,
                    CONVERT(varchar,m.ScheduledDate,101) AS Scheduled,
                    m.MechanicName AS Mechanic,
                    m.Cost
                FROM CarMaintenance m
                JOIN Cars ca ON m.CarID=ca.CarID
                WHERE m.ScheduledDate >= @from AND m.ScheduledDate <= @to
                ORDER BY m.MaintenanceID DESC", conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@from", FilterFrom);
                adapter.SelectCommand.Parameters.AddWithValue("@to", FilterTo);
                var dt = new DataTable(); adapter.Fill(dt);
                dgvMaintenance.DataSource = dt; dgvMaintenance.ClearSelection();
            }
        }
    }
}