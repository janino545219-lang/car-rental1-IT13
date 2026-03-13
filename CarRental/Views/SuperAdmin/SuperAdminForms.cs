using System;
using System.Drawing;
using System.Windows.Forms;
using CarRental.Views.Admin;

namespace CarRental
{
    public partial class SuperAdminForms : Form
    {
        private Button currentButton;

        public SuperAdminForms()
        {
            InitializeComponent();
        }

        private void SuperAdminForms_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        // ── Highlight active sidebar button ───────────────────────────────
        private void HighlightButton(Button button)
        {
            if (currentButton != null)
                currentButton.BackColor = Color.FromArgb(41, 44, 51);
            currentButton = button;
            currentButton.BackColor = Color.FromArgb(0, 122, 204);
        }

        // ── Load child form into main panel ───────────────────────────────
        private void LoadForm(Form form)
        {
            panelMain.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelMain.Controls.Add(form);
            form.Show();
        }

        // ── Sidebar handlers ──────────────────────────────────────────────
        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            HighlightButton(btnUserManagement);
            LoadForm(new UserManagementForm());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            HighlightButton(btnReports);
            LoadForm(new AdminReportsForm());
        }

        private void btnTNC_Click(object sender, EventArgs e)
        {
            HighlightButton(btnTNC);
            LoadForm(new SuperAdminTNCForm());
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            HighlightButton(btnPayments);
            LoadForm(new SuperAdminPaymentsForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }
    }
}