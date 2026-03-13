using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CarRental
{
    public partial class ManagerForms : Form
    {
        private Button currentButton;

        public ManagerForms()
        {
            InitializeComponent();
        }

        private void ManagerForms_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void HighlightButton(Button button)
        {
            if (currentButton != null)
                currentButton.BackColor = Color.FromArgb(41, 44, 51);
            currentButton = button;
            currentButton.BackColor = Color.FromArgb(0, 122, 204);
        }

        private void btnAddCars_Click(object sender, EventArgs e)
        {
            HighlightButton(btnAddCars);
            LoadForm(new AddCarForm());
        }

        private void btnArchiveCars_Click(object sender, EventArgs e)
        {
            HighlightButton(btnArchiveCars);
            LoadForm(new ArchiveCarsForm());
        }

        private void btnCarMaintenance_Click(object sender, EventArgs e)
        {
            HighlightButton(btnCarMaintenance);
            LoadForm(new CarMaintenanceForm());
        }

        private void btnCreateService_Click(object sender, EventArgs e)
        {
            HighlightButton(btnCreateService);
            LoadForm(new CreateServiceForm());  // ← NOW LOADS THE REAL FORM
        }

        private void btnMechanicService_Click(object sender, EventArgs e)
        {
            HighlightButton(btnMechanicService);
            LoadForm(new MechanicServiceForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?",
                "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void LoadForm(Form form)
        {
            panelMain.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelMain.Controls.Add(form);
            form.Show();
        }
    }
}