using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRental
{
    /// <summary>
    /// Read-only T&C viewer for admin/users.
    /// Reads the content that SuperAdmin sets in SuperAdminTNCForm.
    /// </summary>
    public partial class TermsAndConditionsForm : Form
    {
        private readonly string _cs =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;TrustServerCertificate=True";

        private RichTextBox rtbContent;
        private CheckBox chkAgree;
        private Button btnAgree, btnDecline;
        private Label lblTitle, lblMeta;

        public bool UserAgreed { get; private set; } = false;

        public TermsAndConditionsForm()
        {
            BuildUI();
            LoadTNC();
        }

        private void BuildUI()
        {
            this.Text = "Terms and Conditions";
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);
            this.StartPosition = FormStartPosition.CenterParent;

            // ── Header ─────────────────────────────────────────────────────
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.White
            };
            lblTitle = new Label
            {
                Text = "📋  Terms and Conditions",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 31, 31),
                AutoSize = true,
                Location = new Point(24, 10)
            };
            lblMeta = new Label
            {
                Text = "Effective Date: — | Last Updated: —",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(26, 42)
            };
            pnlTop.Controls.AddRange(new Control[] { lblTitle, lblMeta });

            // Divider
            var pnlDiv = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(220, 225, 235) };

            // ── Content ────────────────────────────────────────────────────
            rtbContent = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(40, 40, 40),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = true,
                Padding = new Padding(16)
            };

            // ── Bottom bar ─────────────────────────────────────────────────
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.FromArgb(31, 31, 31)
            };

            chkAgree = new CheckBox
            {
                Text = "I have read and agree to all Terms and Conditions",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(16, 16),
                Cursor = Cursors.Hand
            };
            chkAgree.CheckedChanged += (s, e) => btnAgree.Enabled = chkAgree.Checked;

            btnAgree = new Button
            {
                Text = "✔  I Agree",
                Size = new Size(120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false,
                DialogResult = DialogResult.OK
            };
            btnAgree.FlatAppearance.BorderSize = 0;
            btnAgree.Click += (s, e) => { UserAgreed = true; this.Close(); };

            btnDecline = new Button
            {
                Text = "✖  Decline",
                Size = new Size(110, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnDecline.FlatAppearance.BorderSize = 0;
            btnDecline.Click += (s, e) => { UserAgreed = false; this.Close(); };

            pnlBottom.Controls.AddRange(new Control[] { chkAgree, btnAgree, btnDecline });
            pnlBottom.SizeChanged += (s, e) =>
            {
                btnDecline.Location = new Point(pnlBottom.Width - 126, 9);
                btnAgree.Location = new Point(pnlBottom.Width - 254, 9);
            };

            this.Controls.Add(rtbContent);
            this.Controls.Add(pnlDiv);
            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlBottom);
        }

        private void LoadTNC()
        {
            try
            {
                using (var conn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 Title, EffectiveDate, Content, LastUpdated FROM TermsAndConditions ORDER BY Id",
                    conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            lblTitle.Text = "📋  " + r.GetString(0);
                            lblMeta.Text = $"Effective Date: {r.GetString(1)}  |  Last Updated: {r.GetDateTime(3):MMMM yyyy}";
                            rtbContent.Text = r.GetString(2);
                        }
                        else
                        {
                            rtbContent.Text = "No Terms and Conditions have been set yet. Please contact your Super Admin.";
                        }
                    }
                }
            }
            catch
            {
                rtbContent.Text = "Unable to load Terms and Conditions. Please check your database connection.";
            }
        }
    }
}