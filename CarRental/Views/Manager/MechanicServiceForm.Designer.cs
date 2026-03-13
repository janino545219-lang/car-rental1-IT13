namespace CarRental
{
    partial class MechanicServiceForm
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
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.grpMechanicInfo = new System.Windows.Forms.GroupBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblSpecialty = new System.Windows.Forms.Label();
            this.txtSpecialty = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblSelectMechanic = new System.Windows.Forms.Label();
            this.cmbMechanicName = new System.Windows.Forms.ComboBox();
            this.btnAddMechanic = new System.Windows.Forms.Button();
            this.btnUpdateMechanic = new System.Windows.Forms.Button();
            this.btnDeleteMechanic = new System.Windows.Forms.Button();
            this.btnClearMechanic = new System.Windows.Forms.Button();
            this.grpAssignMaintenance = new System.Windows.Forms.GroupBox();
            this.lblAssignMechanic = new System.Windows.Forms.Label();
            this.cmbAssignMechanic = new System.Windows.Forms.ComboBox();
            this.lblMaintenance = new System.Windows.Forms.Label();
            this.cmbMaintenance = new System.Windows.Forms.ComboBox();
            this.lblMaintenanceDetails = new System.Windows.Forms.Label();
            this.txtMaintenanceDetails = new System.Windows.Forms.TextBox();
            this.btnAssign = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabMechanics = new System.Windows.Forms.TabPage();
            this.dgvMechanics = new System.Windows.Forms.DataGridView();
            this.tabAssignments = new System.Windows.Forms.TabPage();
            this.dgvAssignments = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 60;
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Text = "Mechanic Service";

            // pnlLeft
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Width = 330;
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlLeft.AutoScroll = true;
            this.pnlLeft.Controls.Add(this.grpAssignMaintenance);
            this.pnlLeft.Controls.Add(this.grpMechanicInfo);

            // grpMechanicInfo
            this.grpMechanicInfo.Text = "Mechanic Details";
            this.grpMechanicInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpMechanicInfo.Location = new System.Drawing.Point(10, 10);
            this.grpMechanicInfo.Size = new System.Drawing.Size(305, 375);
            this.grpMechanicInfo.BackColor = System.Drawing.Color.White;

            // First Name
            this.lblFirstName.Text = "First Name:";
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFirstName.Location = new System.Drawing.Point(12, 28);
            this.lblFirstName.Size = new System.Drawing.Size(275, 18);

            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFirstName.Location = new System.Drawing.Point(12, 48);
            this.txtFirstName.Size = new System.Drawing.Size(275, 26);
            this.txtFirstName.PlaceholderText = "e.g. Jeremie";

            // Last Name
            this.lblLastName.Text = "Last Name:";
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLastName.Location = new System.Drawing.Point(12, 82);
            this.lblLastName.Size = new System.Drawing.Size(275, 18);

            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLastName.Location = new System.Drawing.Point(12, 102);
            this.txtLastName.Size = new System.Drawing.Size(275, 26);
            this.txtLastName.PlaceholderText = "e.g. Anino";

            // Specialty
            this.lblSpecialty.Text = "Specialty:";
            this.lblSpecialty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSpecialty.Location = new System.Drawing.Point(12, 136);
            this.lblSpecialty.Size = new System.Drawing.Size(275, 18);

            this.txtSpecialty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSpecialty.Location = new System.Drawing.Point(12, 156);
            this.txtSpecialty.Size = new System.Drawing.Size(275, 26);
            this.txtSpecialty.PlaceholderText = "e.g. Tire Rotation, Change Oil...";

            // Phone
            this.lblPhone.Text = "Phone Number:";
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.Location = new System.Drawing.Point(12, 190);
            this.lblPhone.Size = new System.Drawing.Size(275, 18);

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location = new System.Drawing.Point(12, 210);
            this.txtPhone.Size = new System.Drawing.Size(275, 26);
            this.txtPhone.PlaceholderText = "Optional phone number";

            // Select Existing Mechanic (for Edit/Delete)
            this.lblSelectMechanic.Text = "Select Existing Mechanic to Edit / Delete:";
            this.lblSelectMechanic.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSelectMechanic.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblSelectMechanic.Location = new System.Drawing.Point(12, 246);
            this.lblSelectMechanic.Size = new System.Drawing.Size(275, 18);

            this.cmbMechanicName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMechanicName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbMechanicName.Location = new System.Drawing.Point(12, 266);
            this.cmbMechanicName.Size = new System.Drawing.Size(275, 26);
            this.cmbMechanicName.SelectedIndexChanged += new System.EventHandler(this.cmbMechanicName_SelectedIndexChanged);

            // Buttons
            this.btnAddMechanic.Text = "Add";
            this.btnAddMechanic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddMechanic.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnAddMechanic.ForeColor = System.Drawing.Color.White;
            this.btnAddMechanic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMechanic.FlatAppearance.BorderSize = 0;
            this.btnAddMechanic.Location = new System.Drawing.Point(12, 306);
            this.btnAddMechanic.Size = new System.Drawing.Size(62, 30);
            this.btnAddMechanic.Click += new System.EventHandler(this.btnAddMechanic_Click);

            this.btnUpdateMechanic.Text = "Update";
            this.btnUpdateMechanic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdateMechanic.BackColor = System.Drawing.Color.FromArgb(16, 124, 16);
            this.btnUpdateMechanic.ForeColor = System.Drawing.Color.White;
            this.btnUpdateMechanic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateMechanic.FlatAppearance.BorderSize = 0;
            this.btnUpdateMechanic.Location = new System.Drawing.Point(80, 306);
            this.btnUpdateMechanic.Size = new System.Drawing.Size(72, 30);
            this.btnUpdateMechanic.Click += new System.EventHandler(this.btnUpdateMechanic_Click);

            this.btnDeleteMechanic.Text = "Delete";
            this.btnDeleteMechanic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteMechanic.BackColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.btnDeleteMechanic.ForeColor = System.Drawing.Color.White;
            this.btnDeleteMechanic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteMechanic.FlatAppearance.BorderSize = 0;
            this.btnDeleteMechanic.Location = new System.Drawing.Point(158, 306);
            this.btnDeleteMechanic.Size = new System.Drawing.Size(66, 30);
            this.btnDeleteMechanic.Click += new System.EventHandler(this.btnDeleteMechanic_Click);

            this.btnClearMechanic.Text = "Clear";
            this.btnClearMechanic.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearMechanic.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.btnClearMechanic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearMechanic.FlatAppearance.BorderSize = 0;
            this.btnClearMechanic.Location = new System.Drawing.Point(230, 306);
            this.btnClearMechanic.Size = new System.Drawing.Size(58, 30);
            this.btnClearMechanic.Click += new System.EventHandler(this.btnClearMechanic_Click);

            this.grpMechanicInfo.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblFirstName,      this.txtFirstName,
                this.lblLastName,       this.txtLastName,
                this.lblSpecialty,      this.txtSpecialty,
                this.lblPhone,          this.txtPhone,
                this.lblSelectMechanic, this.cmbMechanicName,
                this.btnAddMechanic,    this.btnUpdateMechanic,
                this.btnDeleteMechanic, this.btnClearMechanic
            });

            // grpAssignMaintenance
            this.grpAssignMaintenance.Text = "Assign Mechanic to Maintenance";
            this.grpAssignMaintenance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAssignMaintenance.Location = new System.Drawing.Point(10, 398);
            this.grpAssignMaintenance.Size = new System.Drawing.Size(305, 235);
            this.grpAssignMaintenance.BackColor = System.Drawing.Color.White;

            this.lblAssignMechanic.Text = "Mechanic (Name - Specialty):";
            this.lblAssignMechanic.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAssignMechanic.Location = new System.Drawing.Point(12, 28);
            this.lblAssignMechanic.Size = new System.Drawing.Size(275, 18);

            this.cmbAssignMechanic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssignMechanic.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbAssignMechanic.Location = new System.Drawing.Point(12, 48);
            this.cmbAssignMechanic.Size = new System.Drawing.Size(275, 26);

            this.lblMaintenance.Text = "Pending Maintenance Job:";
            this.lblMaintenance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaintenance.Location = new System.Drawing.Point(12, 82);
            this.lblMaintenance.Size = new System.Drawing.Size(275, 18);

            this.cmbMaintenance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaintenance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbMaintenance.Location = new System.Drawing.Point(12, 102);
            this.cmbMaintenance.Size = new System.Drawing.Size(275, 26);
            this.cmbMaintenance.SelectedIndexChanged += new System.EventHandler(this.cmbMaintenance_SelectedIndexChanged);

            this.lblMaintenanceDetails.Text = "Maintenance Details:";
            this.lblMaintenanceDetails.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaintenanceDetails.Location = new System.Drawing.Point(12, 136);
            this.lblMaintenanceDetails.Size = new System.Drawing.Size(275, 18);

            this.txtMaintenanceDetails.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMaintenanceDetails.Location = new System.Drawing.Point(12, 156);
            this.txtMaintenanceDetails.Size = new System.Drawing.Size(275, 26);
            this.txtMaintenanceDetails.ReadOnly = true;
            this.txtMaintenanceDetails.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            this.btnAssign.Text = "Assign Mechanic";
            this.btnAssign.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAssign.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnAssign.ForeColor = System.Drawing.Color.White;
            this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.FlatAppearance.BorderSize = 0;
            this.btnAssign.Location = new System.Drawing.Point(12, 194);
            this.btnAssign.Size = new System.Drawing.Size(275, 30);
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);

            this.grpAssignMaintenance.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblAssignMechanic,     this.cmbAssignMechanic,
                this.lblMaintenance,        this.cmbMaintenance,
                this.lblMaintenanceDetails, this.txtMaintenanceDetails,
                this.btnAssign
            });

            // pnlRight
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Padding = new System.Windows.Forms.Padding(10);
            this.pnlRight.Controls.Add(this.tabControl);

            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControl.Controls.Add(this.tabMechanics);
            this.tabControl.Controls.Add(this.tabAssignments);

            this.tabMechanics.Text = "  Mechanic Roster  ";
            this.tabMechanics.Padding = new System.Windows.Forms.Padding(5);
            this.tabMechanics.Controls.Add(this.dgvMechanics);

            this.dgvMechanics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMechanics.ReadOnly = true;
            this.dgvMechanics.AllowUserToAddRows = false;
            this.dgvMechanics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMechanics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMechanics.RowHeadersVisible = false;
            this.dgvMechanics.BackgroundColor = System.Drawing.Color.White;
            this.dgvMechanics.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMechanics.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            this.dgvMechanics.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMechanics.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvMechanics.EnableHeadersVisualStyles = false;
            this.dgvMechanics.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMechanics_CellClick);

            this.tabAssignments.Text = "  Maintenance Assignments  ";
            this.tabAssignments.Padding = new System.Windows.Forms.Padding(5);
            this.tabAssignments.Controls.Add(this.dgvAssignments);

            this.dgvAssignments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAssignments.ReadOnly = true;
            this.dgvAssignments.AllowUserToAddRows = false;
            this.dgvAssignments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAssignments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAssignments.RowHeadersVisible = false;
            this.dgvAssignments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAssignments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAssignments.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 31, 31);
            this.dgvAssignments.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAssignments.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvAssignments.EnableHeadersVisualStyles = false;

            // pnlBottom
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Height = 36;
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.pnlBottom.Controls.Add(this.btnRefresh);
            this.pnlBottom.Controls.Add(this.lblStatus);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblStatus.Location = new System.Drawing.Point(12, 10);
            this.lblStatus.Text = "Ready.";

            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Size = new System.Drawing.Size(100, 26);
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(1050, 680);
            this.Text = "Mechanic Service - Car Rental System";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHeader);
            this.Load += new System.EventHandler(this.MechanicServiceForm_Load);

            this.pnlBottom.SizeChanged += (s, ev) => {
                this.btnRefresh.Location = new System.Drawing.Point(this.pnlBottom.Width - 116, 5);
            };
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox grpMechanicInfo;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblSpecialty;
        private System.Windows.Forms.TextBox txtSpecialty;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblSelectMechanic;
        private System.Windows.Forms.ComboBox cmbMechanicName;
        private System.Windows.Forms.Button btnAddMechanic;
        private System.Windows.Forms.Button btnUpdateMechanic;
        private System.Windows.Forms.Button btnDeleteMechanic;
        private System.Windows.Forms.Button btnClearMechanic;
        private System.Windows.Forms.GroupBox grpAssignMaintenance;
        private System.Windows.Forms.Label lblAssignMechanic;
        private System.Windows.Forms.ComboBox cmbAssignMechanic;
        private System.Windows.Forms.Label lblMaintenance;
        private System.Windows.Forms.ComboBox cmbMaintenance;
        private System.Windows.Forms.Label lblMaintenanceDetails;
        private System.Windows.Forms.TextBox txtMaintenanceDetails;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabMechanics;
        private System.Windows.Forms.DataGridView dgvMechanics;
        private System.Windows.Forms.TabPage tabAssignments;
        private System.Windows.Forms.DataGridView dgvAssignments;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRefresh;
    }
}