using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRental.Views.Admin
{
    public partial class CreateServiceApprovalForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;";

        private Panel pnlTop;
        private Label lblTitle;
        private ComboBox cmbFilter;
        private Button btnRefresh;
        private DataGridView dgvServices;
        private Panel pnlBottom;
        private Label lblRemarks;
        private TextBox txtRemarks;
        private Button btnApprove;
        private Button btnReject;
        private Label lblStatus;

        public CreateServiceApprovalForm()
        {
            InitializeComponent();
            BuildUI();
            LoadRequests();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);

            // ── Top Panel ──
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(15, 0, 15, 0)
            };

            lblTitle = new Label
            {
                Text = "Create Service Approval",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 44, 51),
                AutoSize = true,
                Location = new Point(15, 15)
            };

            Label lblFilter = new Label
            {
                Text = "Filter:",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(320, 20)
            };

            cmbFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(370, 17),
                Width = 130
            };
            cmbFilter.Items.AddRange(new object[] { "All", "Pending", "Approved", "Rejected" });
            cmbFilter.SelectedIndex = 1;
            cmbFilter.SelectedIndexChanged += (s, e) => LoadRequests();

            btnRefresh = new Button
            {
                Text = "↻ Refresh",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(90, 30),
                Location = new Point(515, 14)
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadRequests();

            pnlTop.Controls.AddRange(new Control[] { lblTitle, lblFilter, cmbFilter, btnRefresh });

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
            dgvServices.SelectionChanged += DgvServices_SelectionChanged;

            // ── Bottom Panel ──
            pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 100,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            lblRemarks = new Label
            {
                Text = "Admin Remarks (optional):",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(15, 12)
            };

            txtRemarks = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(15, 32),
                Width = 500,
                Height = 30,
                PlaceholderText = "Enter reason for approval or rejection...",
                BorderStyle = BorderStyle.FixedSingle
            };

            btnApprove = new Button
            {
                Text = "✔  Approve",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(130, 40),
                Location = new Point(530, 25),
                Enabled = false
            };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += BtnApprove_Click;

            btnReject = new Button
            {
                Text = "✘  Reject",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(130, 40),
                Location = new Point(675, 25),
                Enabled = false
            };
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.Click += BtnReject_Click;

            lblStatus = new Label
            {
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(15, 75)
            };

            pnlBottom.Controls.AddRange(new Control[]
                { lblRemarks, txtRemarks, btnApprove, btnReject, lblStatus });

            // ── Assemble ──
            this.Controls.Add(dgvServices);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlTop);
        }

        private void LoadRequests()
        {
            try
            {
                string filter = cmbFilter.SelectedItem?.ToString() ?? "Pending";
                string where = filter == "All" ? "" : "WHERE Status = @Status";

                string query = $@"
                    SELECT
                        ServiceID,
                        ServiceName   AS [Service Name],
                        RatePerDay    AS [Rate/Day],
                        Description,
                        Status,
                        AdminRemarks  AS [Admin Remarks],
                        RequestedDate AS [Requested],
                        ReviewedDate  AS [Reviewed]
                    FROM CustomServices
                    {where}
                    ORDER BY
                        CASE Status WHEN 'Pending' THEN 0 WHEN 'Approved' THEN 1 ELSE 2 END,
                        RequestedDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (filter != "All")
                            cmd.Parameters.AddWithValue("@Status", filter);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvServices.DataSource = dt;
                        }
                    }
                }

                if (dgvServices.Columns.Contains("ServiceID"))
                    dgvServices.Columns["ServiceID"].Visible = false;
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
                if (dgvServices.Columns.Contains("Admin Remarks"))
                    dgvServices.Columns["Admin Remarks"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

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
                btnApprove.Enabled = false;
                btnReject.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvServices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                btnApprove.Enabled = false;
                btnReject.Enabled = false;
                return;
            }
            bool isPending = dgvServices.SelectedRows[0].Cells["Status"].Value?.ToString() == "Pending";
            btnApprove.Enabled = isPending;
            btnReject.Enabled = isPending;
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0) return;

            int serviceID = Convert.ToInt32(dgvServices.SelectedRows[0].Cells["ServiceID"].Value);
            string serviceName = dgvServices.SelectedRows[0].Cells["Service Name"].Value?.ToString();
            decimal rate = Convert.ToDecimal(dgvServices.SelectedRows[0].Cells["Rate/Day"].Value);

            if (MessageBox.Show(
                $"Approve '{serviceName}' at ${rate:N2}/day?\n\nOnce approved, it will appear as a checkbox in Create Car Rental.",
                "Confirm Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                        UPDATE CustomServices
                        SET Status = 'Approved',
                            ReviewedDate = GETDATE(),
                            AdminRemarks = @Remarks
                        WHERE ServiceID = @ServiceID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ServiceID", serviceID);
                        cmd.Parameters.AddWithValue("@Remarks",
                            string.IsNullOrWhiteSpace(txtRemarks.Text)
                                ? (object)DBNull.Value
                                : txtRemarks.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    $"✔ '{serviceName}' is APPROVED.\nIt will now appear in Additional Services on Create Car Rental.",
                    "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtRemarks.Clear();
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error approving: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0) return;

            if (string.IsNullOrWhiteSpace(txtRemarks.Text))
            {
                MessageBox.Show("Please provide a reason for rejection in the remarks field.",
                    "Remarks Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRemarks.Focus();
                return;
            }

            int serviceID = Convert.ToInt32(dgvServices.SelectedRows[0].Cells["ServiceID"].Value);
            string serviceName = dgvServices.SelectedRows[0].Cells["Service Name"].Value?.ToString();

            if (MessageBox.Show(
                $"Reject '{serviceName}'?\nThis service will NOT be added to the system.",
                "Confirm Rejection", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                        UPDATE CustomServices
                        SET Status = 'Rejected',
                            ReviewedDate = GETDATE(),
                            AdminRemarks = @Remarks
                        WHERE ServiceID = @ServiceID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ServiceID", serviceID);
                        cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"✘ '{serviceName}' has been REJECTED.",
                    "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtRemarks.Clear();
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error rejecting: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}