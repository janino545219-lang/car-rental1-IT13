using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRental
{
    public partial class CreateServiceForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;";

        private Panel pnlTop;
        private Label lblTitle;
        private Panel pnlInput;
        private Label lblServiceName, lblRate, lblDescription;
        private TextBox txtServiceName, txtRate, txtDescription;
        private Button btnSubmit, btnClear;
        private DataGridView dgvServices;
        private Label lblStatus;
        private Button btnRefresh;

        public CreateServiceForm()
        {
            InitializeComponent();
            BuildUI();
            LoadServices();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);

            // ── Top Panel ──
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White
            };
            lblTitle = new Label
            {
                Text = "Create New Service",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 44, 51),
                AutoSize = true,
                Location = new Point(15, 15)
            };
            pnlTop.Controls.Add(lblTitle);

            // ── Input Panel ──
            pnlInput = new Panel
            {
                Dock = DockStyle.Top,
                Height = 155,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            lblServiceName = new Label
            {
                Text = "Service Name:",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(15, 15)
            };
            txtServiceName = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(15, 35),
                Width = 280,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "e.g. Airport Pickup"
            };

            lblRate = new Label
            {
                Text = "Rate Per Day ($):",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(320, 15)
            };
            txtRate = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(320, 35),
                Width = 150,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "e.g. 25.00"
            };

            lblDescription = new Label
            {
                Text = "Description (optional):",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(15, 70)
            };
            txtDescription = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(15, 90),
                Width = 455,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Brief description of this service..."
            };

            btnSubmit = new Button
            {
                Text = "✔  Submit for Approval",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(185, 38),
                Location = new Point(490, 48)
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += BtnSubmit_Click;

            btnClear = new Button
            {
                Text = "Clear",
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(90, 38),
                Location = new Point(690, 48)
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearInputs();

            pnlInput.Controls.AddRange(new Control[]
            {
                lblServiceName, txtServiceName,
                lblRate, txtRate,
                lblDescription, txtDescription,
                btnSubmit, btnClear
            });

            // ── Mid bar ──
            Panel pnlMid = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(245, 246, 250)
            };
            Label lblGridTitle = new Label
            {
                Text = "  Submitted Services",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 44, 51),
                AutoSize = true,
                Location = new Point(15, 10)
            };
            btnRefresh = new Button
            {
                Text = "↻ Refresh",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(90, 28),
                Location = new Point(820, 6)
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadServices();
            pnlMid.Controls.AddRange(new Control[] { lblGridTitle, btnRefresh });

            // ── DataGridView ──
            dgvServices = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(245, 246, 250),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 10F),
                ColumnHeadersHeight = 40,
                GridColor = Color.FromArgb(220, 220, 220),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };
            dgvServices.RowTemplate.Height = 36;
            dgvServices.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 44, 51);
            dgvServices.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvServices.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvServices.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvServices.EnableHeadersVisualStyles = false;
            dgvServices.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            dgvServices.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 238, 245);

            // ── Status bar ──
            Panel pnlStatusBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                BackColor = Color.White
            };
            lblStatus = new Label
            {
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(15, 8)
            };
            pnlStatusBar.Controls.Add(lblStatus);

            // ── Assemble ──
            this.Controls.Add(dgvServices);
            this.Controls.Add(pnlMid);
            this.Controls.Add(pnlInput);
            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlStatusBar);
        }

        private void LoadServices()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            ServiceName   AS [Service Name],
                            RatePerDay    AS [Rate/Day],
                            Description,
                            Status,
                            AdminRemarks  AS [Admin Remarks],
                            RequestedDate AS [Requested],
                            ReviewedDate  AS [Reviewed]
                        FROM CustomServices
                        ORDER BY RequestedDate DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvServices.DataSource = dt;
                    }
                }

                if (dgvServices.Columns.Contains("Rate/Day"))
                    dgvServices.Columns["Rate/Day"].DefaultCellStyle.Format = "C2";
                if (dgvServices.Columns.Contains("Requested"))
                    dgvServices.Columns["Requested"].DefaultCellStyle.Format = "MM/dd/yyyy hh:mm tt";
                if (dgvServices.Columns.Contains("Reviewed"))
                    dgvServices.Columns["Reviewed"].DefaultCellStyle.Format = "MM/dd/yyyy hh:mm tt";

                foreach (DataGridViewColumn col in dgvServices.Columns)
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (dgvServices.Columns.Contains("Service Name"))
                    dgvServices.Columns["Service Name"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                if (dgvServices.Columns.Contains("Description"))
                    dgvServices.Columns["Description"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                foreach (DataGridViewRow row in dgvServices.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString();
                    switch (status)
                    {
                        case "Pending":
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(243, 156, 18);
                            row.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        case "Approved":
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(39, 174, 96);
                            break;
                        case "Rejected":
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                            break;
                    }
                }

                lblStatus.Text = $"Showing {dgvServices.Rows.Count} record(s).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading services: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceName.Text))
            {
                MessageBox.Show("Please enter a service name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServiceName.Focus();
                return;
            }

            if (!decimal.TryParse(txtRate.Text, out decimal rate) || rate <= 0)
            {
                MessageBox.Show("Please enter a valid rate per day (e.g. 25.00).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRate.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO CustomServices (ServiceName, RatePerDay, Description)
                        VALUES (@ServiceName, @RatePerDay, @Description)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ServiceName", txtServiceName.Text.Trim());
                        cmd.Parameters.AddWithValue("@RatePerDay", rate);
                        cmd.Parameters.AddWithValue("@Description",
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? (object)DBNull.Value
                                : txtDescription.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    $"'{txtServiceName.Text.Trim()}' submitted for Admin approval!\n\nIt will appear in Additional Services on Create Car Rental once approved.",
                    "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputs();
                LoadServices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting service: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtServiceName.Clear();
            txtRate.Clear();
            txtDescription.Clear();
            txtServiceName.Focus();
        }
    }
}