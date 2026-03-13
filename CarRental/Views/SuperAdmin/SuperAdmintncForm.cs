using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRental
{
    /// <summary>
    /// SuperAdmin can edit the Terms & Conditions text that users see.
    /// The T&C content is stored in a simple TermsAndConditions table
    /// (auto-created on first run if it doesn't exist).
    /// </summary>
    public partial class SuperAdminTNCForm : Form
    {
        private readonly string _cs =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=CARRENTALDB;Integrated Security=True;TrustServerCertificate=True";

        private RichTextBox rtbContent;
        private TextBox txtTitle, txtEffectiveDate;
        private Button btnSave, btnRevert;
        private Label lblLastUpdated, lblStatus;
        private int _recordId = -1;
        private string _originalContent = "";

        public SuperAdminTNCForm()
        {
            BuildUI();
            EnsureTableExists();
            LoadTNC();
        }

        private void BuildUI()
        {
            this.Text = "Terms & Conditions Editor";
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // ── Header ─────────────────────────────────────────────────────
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.White
            };
            var lblTitle2 = new Label
            {
                Text = "📄  Terms & Conditions Editor",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 31, 31),
                AutoSize = true,
                Location = new Point(24, 14)
            };
            pnlTop.Controls.Add(lblTitle2);

            // ── Metadata bar ───────────────────────────────────────────────
            var pnlMeta = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White,
                Padding = new Padding(24, 0, 24, 0)
            };
            // separator line
            pnlMeta.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(Color.FromArgb(220, 225, 235)),
                    0, 0, pnlMeta.Width, 0);

            int mx = 24, my = 14;
            void AddMeta(string label, Control ctrl, int w)
            {
                var lbl = new Label { Text = label, AutoSize = true, Location = new Point(mx, my + 4), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
                pnlMeta.Controls.Add(lbl);
                mx += lbl.PreferredWidth + 6;
                ctrl.Width = w; ctrl.Height = 28; ctrl.Location = new Point(mx, my);
                if (ctrl is TextBox tb) tb.BorderStyle = BorderStyle.FixedSingle;
                pnlMeta.Controls.Add(ctrl);
                mx += w + 20;
            }

            txtTitle = new TextBox { Font = new Font("Segoe UI", 9f) };
            AddMeta("Document Title:", txtTitle, 260);

            txtEffectiveDate = new TextBox { Font = new Font("Segoe UI", 9f) };
            AddMeta("Effective Date:", txtEffectiveDate, 160);

            lblLastUpdated = new Label
            {
                Text = "Last Updated: —",
                AutoSize = true,
                Location = new Point(mx, my + 4),
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.DimGray
            };
            pnlMeta.Controls.Add(lblLastUpdated);

            // ── Bottom action bar ──────────────────────────────────────────
            var pnlAction = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.White,
                Padding = new Padding(24, 0, 24, 0)
            };
            pnlAction.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(Color.FromArgb(220, 225, 235)),
                    0, 0, pnlAction.Width, 0);

            lblStatus = new Label
            {
                Text = "",
                AutoSize = true,
                Location = new Point(24, 16),
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(22, 160, 133)
            };

            btnRevert = new Button
            {
                Text = "↩  Revert Changes",
                Size = new Size(150, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(225, 228, 235),
                ForeColor = Color.FromArgb(60, 70, 90),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRevert.FlatAppearance.BorderSize = 0;
            btnRevert.Click += (s, e) =>
            {
                rtbContent.Text = _originalContent;
                lblStatus.Text = "Changes reverted.";
                lblStatus.ForeColor = Color.DimGray;
            };

            btnSave = new Button
            {
                Text = "💾  Save Changes",
                Size = new Size(150, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            pnlAction.Controls.Add(lblStatus);
            pnlAction.SizeChanged += (s, e) =>
            {
                btnSave.Location = new Point(pnlAction.Width - 174, 10);
                btnRevert.Location = new Point(pnlAction.Width - 334, 10);
            };
            pnlAction.Controls.Add(btnSave);
            pnlAction.Controls.Add(btnRevert);

            // ── Rich text editor ───────────────────────────────────────────
            rtbContent = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 30),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = true,
                Multiline = true,
            };
            rtbContent.TextChanged += (s, e) =>
            {
                bool changed = rtbContent.Text != _originalContent;
                lblStatus.Text = changed ? "● Unsaved changes" : "";
                lblStatus.ForeColor = Color.FromArgb(200, 80, 0);
            };

            // Outer panel provides margin around the RichTextBox
            var pnlEditor = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 10)
            };
            pnlEditor.Controls.Add(rtbContent);

            // ── Wire up ────────────────────────────────────────────────────
            this.Controls.Add(pnlEditor);
            this.Controls.Add(pnlAction);
            this.Controls.Add(pnlMeta);
            this.Controls.Add(pnlTop);
        }

        // ── DB: ensure TermsAndConditions table exists ────────────────────
        private void EnsureTableExists()
        {
            try
            {
                using (var conn = new SqlConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='TermsAndConditions')
                        BEGIN
                            CREATE TABLE TermsAndConditions (
                                Id            INT IDENTITY(1,1) PRIMARY KEY,
                                Title         NVARCHAR(200) NOT NULL DEFAULT 'Terms and Conditions',
                                EffectiveDate NVARCHAR(100) NOT NULL DEFAULT 'January 1, 2025',
                                Content       NVARCHAR(MAX) NOT NULL,
                                LastUpdated   DATETIME NOT NULL DEFAULT GETDATE()
                            );
                            INSERT INTO TermsAndConditions (Title, EffectiveDate, Content)
                            VALUES (
                                'TERMS AND CONDITIONS — CAR RENTAL SYSTEM',
                                'January 1, 2025',
                                'Please read these Terms and Conditions carefully before renting a vehicle from our Car Rental System. By proceeding with a rental, you confirm that you have read, understood, and agreed to be bound by these terms.

SECTION 1: ELIGIBILITY REQUIREMENTS

1.1  AGE REQUIREMENT
     The minimum age to rent a vehicle is 21 years old. Renters between 21-25 years old may be subject to a young driver surcharge fee.

1.2  VALID DRIVER''S LICENSE
     A valid, government-issued driver''s license is required at the time of pickup. International renters must present an International Driving Permit (IDP) alongside their home country license.

1.3  IDENTITY VERIFICATION
     A valid government-issued ID (passport, national ID, or driver''s license) must be presented upon vehicle pickup. Failure to provide valid identification will result in cancellation of the rental with no refund.

1.4  CREDIT/DEBIT CARD
     A valid credit or debit card is required for the security deposit. Prepaid cards are not accepted for deposit purposes.

SECTION 2: RENTAL AGREEMENT

2.1  RESERVATION
     All reservations are subject to vehicle availability.

2.2  RENTAL PERIOD
     The rental period begins at the time of vehicle pickup and ends at the agreed return time.

2.3  EXTENSIONS
     If you wish to extend your rental period, you must notify us at least 24 hours before the scheduled return time.'
            );
                        END", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing T&C table:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTNC()
        {
            try
            {
                using (var conn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 Id, Title, EffectiveDate, Content, LastUpdated FROM TermsAndConditions ORDER BY Id", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            _recordId = r.GetInt32(0);
                            txtTitle.Text = r.GetString(1);
                            txtEffectiveDate.Text = r.GetString(2);
                            _originalContent = r.GetString(3);
                            rtbContent.Text = _originalContent;
                            lblLastUpdated.Text = "Last Updated: " + r.GetDateTime(4).ToString("MMMM dd, yyyy hh:mm tt");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading T&C:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbContent.Text))
            {
                MessageBox.Show("Content cannot be empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_cs))
                {
                    conn.Open();
                    if (_recordId < 0)
                    {
                        using (var cmd = new SqlCommand(
                            "INSERT INTO TermsAndConditions (Title,EffectiveDate,Content,LastUpdated) VALUES (@t,@e,@c,GETDATE())",
                            conn))
                        {
                            cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@e", txtEffectiveDate.Text.Trim());
                            cmd.Parameters.AddWithValue("@c", rtbContent.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var cmd = new SqlCommand(
                            "UPDATE TermsAndConditions SET Title=@t, EffectiveDate=@e, Content=@c, LastUpdated=GETDATE() WHERE Id=@id",
                            conn))
                        {
                            cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@e", txtEffectiveDate.Text.Trim());
                            cmd.Parameters.AddWithValue("@c", rtbContent.Text);
                            cmd.Parameters.AddWithValue("@id", _recordId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                _originalContent = rtbContent.Text;
                lblLastUpdated.Text = "Last Updated: " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");
                lblStatus.Text = "✔  Saved successfully!";
                lblStatus.ForeColor = Color.FromArgb(22, 160, 133);
                MessageBox.Show("Terms & Conditions saved successfully!", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving T&C:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}