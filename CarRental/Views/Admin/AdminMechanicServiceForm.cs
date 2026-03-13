using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CarRental.Views.Admin
{
    public partial class AdminMechanicServiceForm : Form
    {
        private readonly string _connectionString =
            "Data Source=localhost\\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;TrustServerCertificate=True";

        public AdminMechanicServiceForm()
        {
            InitializeComponent();
        }

        private void AdminMechanicServiceForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    // Build filter based on selected tab
                    string statusFilter = "";
                    if (tabControl.SelectedTab == tabInProgress)
                        statusFilter = "AND cm.Status = 'In Progress'";
                    else if (tabControl.SelectedTab == tabCompleted)
                        statusFilter = "AND cm.Status = 'Completed'";
                    // tabAll = no filter

                    string query = $@"
                        SELECT
                            cm.MaintenanceID                        AS [ID],
                            c.PlateNumber                           AS [Plate No.],
                            c.CarMaker + ' ' + c.CarModel           AS [Car],
                            cm.MaintenanceType                      AS [Maintenance Type],
                            ISNULL(m.FirstName + ' ' + m.LastName,
                                   cm.MechanicName)                 AS [Assigned Mechanic],
                            ISNULL(m.Specialty, '-')                AS [Specialty],
                            cm.Status                               AS [Status],
                            CONVERT(VARCHAR, cm.ScheduledDate, 107) AS [Scheduled Date],
                            ISNULL(CONVERT(VARCHAR, cm.CompletedDate, 107), '-')
                                                                    AS [Completed Date],
                            ISNULL(CAST(cm.Cost AS VARCHAR), '0.00')AS [Cost],
                            ISNULL(cm.Notes, '-')                   AS [Notes]
                        FROM  CarMaintenance cm
                        INNER JOIN Cars c       ON cm.CarID      = c.CarID
                        LEFT  JOIN Mechanics m  ON cm.MechanicID = m.MechanicID
                        WHERE 1=1 {statusFilter}
                        ORDER BY cm.ScheduledDate DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvMaintenance.DataSource = dt;
                    lblCount.Text = $"Total records: {dt.Rows.Count}";
                    lblLastRefresh.Text = $"Last refreshed: {DateTime.Now:hh:mm:ss tt}";

                    // Color-code Status column
                    foreach (DataGridViewRow row in dgvMaintenance.Rows)
                    {
                        string status = row.Cells["Status"]?.Value?.ToString() ?? "";
                        if (status == "Completed")
                            row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                        else if (status == "In Progress")
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e) => LoadData();

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            if (dgvMaintenance.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.IsNullOrEmpty(keyword) ? "" :
                    $"[Plate No.] LIKE '%{keyword}%' OR [Car] LIKE '%{keyword}%' " +
                    $"OR [Assigned Mechanic] LIKE '%{keyword}%' OR [Maintenance Type] LIKE '%{keyword}%'";
            }
        }
    }
}