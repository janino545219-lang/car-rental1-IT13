using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace CarRental
{
    public partial class MechanicServiceForm : Form
    {
        private readonly string _connectionString =
            "Data Source=localhost\\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;TrustServerCertificate=True";

        private int _selectedMechanicID = -1;

        public MechanicServiceForm()
        {
            InitializeComponent();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  FORM LOAD
        // ═══════════════════════════════════════════════════════════════════
        private void MechanicServiceForm_Load(object sender, EventArgs e)
        {
            LoadMechanics();
            LoadPendingMaintenances();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  DATA LOADERS
        // ═══════════════════════════════════════════════════════════════════
        private void LoadMechanics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                        SELECT MechanicID,
                               FirstName + ' ' + LastName AS FullName,
                               Specialty,
                               PhoneNumber,
                               CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
                        FROM   Mechanics
                        ORDER  BY FirstName, LastName";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Grid
                    dgvMechanics.DataSource = dt;
                    if (dgvMechanics.Columns.Contains("MechanicID"))
                        dgvMechanics.Columns["MechanicID"].Visible = false;

                    // Select Mechanic combo (for edit/delete)
                    cmbMechanicName.Items.Clear();
                    cmbMechanicName.Items.Add(new ComboItem("-- Select Mechanic --", -1));
                    foreach (DataRow row in dt.Rows)
                        cmbMechanicName.Items.Add(new ComboItem(
                            $"{row["FullName"]} - {row["Specialty"]}",
                            Convert.ToInt32(row["MechanicID"])));
                    cmbMechanicName.SelectedIndex = 0;

                    // Assign combo
                    cmbAssignMechanic.Items.Clear();
                    cmbAssignMechanic.Items.Add(new ComboItem("-- Select Mechanic --", -1));
                    foreach (DataRow row in dt.Rows)
                        cmbAssignMechanic.Items.Add(new ComboItem(
                            $"{row["FullName"]} - {row["Specialty"]}",
                            Convert.ToInt32(row["MechanicID"])));
                    cmbAssignMechanic.SelectedIndex = 0;
                }

                SetStatus("Mechanics loaded successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading mechanics:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPendingMaintenances()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string comboQuery = @"
                        SELECT cm.MaintenanceID,
                               c.PlateNumber + ' | ' + c.CarMaker + ' ' + c.CarModel
                               + ' - ' + cm.MaintenanceType AS DisplayText,
                               cm.MaintenanceType,
                               cm.Description
                        FROM   CarMaintenance cm
                        INNER  JOIN Cars c ON cm.CarID = c.CarID
                        WHERE  cm.Status = 'In Progress'
                        ORDER  BY cm.ScheduledDate";

                    SqlDataAdapter da = new SqlDataAdapter(comboQuery, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbMaintenance.Items.Clear();
                    cmbMaintenance.Items.Add(new ComboItem("-- Select Maintenance Job --", -1));
                    foreach (DataRow row in dt.Rows)
                        cmbMaintenance.Items.Add(new ComboItem(
                            row["DisplayText"].ToString(),
                            Convert.ToInt32(row["MaintenanceID"])));
                    cmbMaintenance.SelectedIndex = 0;

                    // Assignments grid
                    string gridQuery = @"
                        SELECT cm.MaintenanceID              AS [ID],
                               c.PlateNumber                 AS [Plate],
                               c.CarMaker + ' ' + c.CarModel AS [Car],
                               cm.MaintenanceType            AS [Maintenance Type],
                               ISNULL(m.FirstName + ' ' + m.LastName, cm.MechanicName)
                                                             AS [Assigned Mechanic],
                               ISNULL(m.Specialty, '')       AS [Specialty],
                               cm.Status                     AS [Status],
                               CONVERT(VARCHAR, cm.ScheduledDate, 101) AS [Scheduled]
                        FROM   CarMaintenance cm
                        INNER  JOIN Cars c ON cm.CarID = c.CarID
                        LEFT   JOIN Mechanics m ON cm.MechanicID = m.MechanicID
                        ORDER  BY cm.ScheduledDate DESC";

                    SqlDataAdapter da2 = new SqlDataAdapter(gridQuery, conn);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    dgvAssignments.DataSource = dt2;
                }

                SetStatus("Maintenance jobs loaded.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading maintenance records:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  MECHANIC CRUD
        // ═══════════════════════════════════════════════════════════════════

        private void btnAddMechanic_Click(object sender, EventArgs e)
        {
            // Use the fields directly on the form — no separate dialog needed
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("Please enter the mechanic's First Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please enter the mechanic's Last Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(specialty))
            {
                MessageBox.Show("Please enter the mechanic's Specialty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSpecialty.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO Mechanics (FirstName, LastName, Specialty, PhoneNumber)
                        VALUES (@fn, @ln, @sp, @ph)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn", firstName);
                        cmd.Parameters.AddWithValue("@ln", lastName);
                        cmd.Parameters.AddWithValue("@sp", specialty);
                        cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(phone)
                                                           ? (object)DBNull.Value : phone);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Mechanic '{firstName} {lastName}' added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearMechanicFields();
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding mechanic:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateMechanic_Click(object sender, EventArgs e)
        {
            if (_selectedMechanicID == -1)
            {
                MessageBox.Show("Please select a mechanic from the grid or dropdown first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("First Name and Last Name cannot be empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(specialty))
            {
                MessageBox.Show("Specialty cannot be empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"
                        UPDATE Mechanics
                        SET    FirstName    = @fn,
                               LastName     = @ln,
                               Specialty    = @sp,
                               PhoneNumber  = @ph,
                               ModifiedDate = GETDATE()
                        WHERE  MechanicID   = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn", firstName);
                        cmd.Parameters.AddWithValue("@ln", lastName);
                        cmd.Parameters.AddWithValue("@sp", specialty);
                        cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(phone)
                                                           ? (object)DBNull.Value : phone);
                        cmd.Parameters.AddWithValue("@id", _selectedMechanicID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Mechanic '{firstName} {lastName}' updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearMechanicFields();
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating mechanic:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteMechanic_Click(object sender, EventArgs e)
        {
            if (_selectedMechanicID == -1)
            {
                MessageBox.Show("Please select a mechanic first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this mechanic?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Mechanics SET IsActive = 0 WHERE MechanicID = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _selectedMechanicID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Mechanic deactivated.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearMechanicFields();
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting mechanic:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearMechanic_Click(object sender, EventArgs e)
        {
            ClearMechanicFields();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  ASSIGN MECHANIC TO MAINTENANCE
        // ═══════════════════════════════════════════════════════════════════

        private void btnAssign_Click(object sender, EventArgs e)
        {
            var mechItem = cmbAssignMechanic.SelectedItem as ComboItem;
            var maintItem = cmbMaintenance.SelectedItem as ComboItem;

            if (mechItem == null || mechItem.Value == -1)
            {
                MessageBox.Show("Please select a mechanic.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (maintItem == null || maintItem.Value == -1)
            {
                MessageBox.Show("Please select a maintenance job.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int mechanicID = mechItem.Value;
            int maintenanceID = maintItem.Value;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    string getMechanicName = "SELECT FirstName + ' ' + LastName FROM Mechanics WHERE MechanicID = @id";
                    string mechanicName;
                    using (SqlCommand cmd = new SqlCommand(getMechanicName, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", mechanicID);
                        mechanicName = cmd.ExecuteScalar()?.ToString() ?? "";
                    }

                    string updateSql = @"
                        UPDATE CarMaintenance
                        SET    MechanicID   = @mid,
                               MechanicName = @mn,
                               ModifiedDate = GETDATE()
                        WHERE  MaintenanceID = @maint";
                    using (SqlCommand cmd = new SqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", mechanicID);
                        cmd.Parameters.AddWithValue("@mn", mechanicName);
                        cmd.Parameters.AddWithValue("@maint", maintenanceID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    $"Mechanic '{mechItem.Text}' assigned to:\n{maintItem.Text}",
                    "Assigned!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error assigning mechanic:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  COMBO / GRID EVENTS
        // ═══════════════════════════════════════════════════════════════════

        private void cmbMechanicName_SelectedIndexChanged(object sender, EventArgs e)
        {
            var item = cmbMechanicName.SelectedItem as ComboItem;
            if (item == null || item.Value == -1)
            {
                ClearMechanicFields();
                return;
            }
            _selectedMechanicID = item.Value;
            LoadMechanicFields(item.Value);
        }

        private void cmbMaintenance_SelectedIndexChanged(object sender, EventArgs e)
        {
            var item = cmbMaintenance.SelectedItem as ComboItem;
            if (item == null || item.Value == -1)
            {
                txtMaintenanceDetails.Text = "";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT cm.MaintenanceType + ' | ' + ISNULL(cm.Description, '')
                               + ' | Scheduled: ' + CONVERT(VARCHAR, cm.ScheduledDate, 101)
                        FROM   CarMaintenance cm
                        WHERE  cm.MaintenanceID = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", item.Value);
                        txtMaintenanceDetails.Text = cmd.ExecuteScalar()?.ToString() ?? "";
                    }
                }
            }
            catch { /* non-critical */ }
        }

        private void dgvMechanics_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMechanics.Rows[e.RowIndex];
            DataRowView drv = row.DataBoundItem as DataRowView;
            if (drv == null) return;

            _selectedMechanicID = Convert.ToInt32(drv.Row["MechanicID"]);
            LoadMechanicFields(_selectedMechanicID);

            foreach (var itm in cmbMechanicName.Items)
            {
                if (itm is ComboItem ci && ci.Value == _selectedMechanicID)
                {
                    cmbMechanicName.SelectedItem = itm;
                    break;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => RefreshAll();

        // ═══════════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════════

        private void LoadMechanicFields(int mechanicID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "SELECT FirstName, LastName, Specialty, PhoneNumber FROM Mechanics WHERE MechanicID = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", mechanicID);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                txtFirstName.Text = rdr["FirstName"].ToString();
                                txtLastName.Text = rdr["LastName"].ToString();
                                txtSpecialty.Text = rdr["Specialty"].ToString();
                                txtPhone.Text = rdr["PhoneNumber"] == DBNull.Value
                                                    ? "" : rdr["PhoneNumber"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading mechanic details:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearMechanicFields()
        {
            _selectedMechanicID = -1;
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtSpecialty.Text = "";
            txtPhone.Text = "";
            cmbMechanicName.SelectedIndex = 0;
        }

        private void RefreshAll()
        {
            LoadMechanics();
            LoadPendingMaintenances();
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = $"{DateTime.Now:HH:mm:ss}  |  {message}";
        }

        // ─── Helper class for ComboBox items ──────────────────────────────
        private class ComboItem
        {
            public string Text { get; }
            public int Value { get; }
            public ComboItem(string text, int value) { Text = text; Value = value; }
            public override string ToString() => Text;
        }
    }
}