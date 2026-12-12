using LostandFoundProject.ADMIN_DASHBOARD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace LostandFoundProject.USER_DASHBOARD
{
    public partial class UserReportAbuse : UserControl
    {
        private string connString = @"Data Source=.\SQLEXPRESS;Initial Catalog=LostandFoundClone;Integrated Security=True;TrustServerCertificate=True;";
        private string selectedEvidencePath = string.Empty;
        public UserReportAbuse()
        {

            InitializeComponent();
            cmbType.Items.AddRange(new object[] { "False / Fraudulent Claim", "Spam or Fake Item Post", "Inappropriate Content", "Harassment or Abuse", "Other" });
            LoadRecentReports();
        }

        private void pnlUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Evidence Image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string uploadsFolder = Path.Combine(Application.StartupPath, "EvidenceUploads");
                    Directory.CreateDirectory(uploadsFolder);

                    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(ofd.FileName)}";
                    string destPath = Path.Combine(uploadsFolder, fileName);
                    File.Copy(ofd.FileName, destPath, true);

                    selectedEvidencePath = destPath;

                    // If you have a PictureBox inside pnlUpload, replace 'picEvidence' with its exact Name:
                    pnlUpload.BackgroundImage = Image.FromFile(destPath);
                    pnlUpload.BackgroundImageLayout = ImageLayout.Zoom;

                    // Hide any child labels/icons inside pnlUpload once image is uploaded
                    foreach (Control c in pnlUpload.Controls)
                        c.Visible = false;
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cmbType.Text))
            {
                MessageBox.Show("Please select a Report Type.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please describe the issue.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Validate that the user entered who they are reporting
            if (string.IsNullOrWhiteSpace(txtRelatedItem.Text))
            {
                MessageBox.Show("Please enter the email or username of the user you are reporting.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // 2. Updated INSERT query saving into ReportedUser
                    string query = @"INSERT INTO AbuseReports 
                             (ReporterEmail, ReportedUser, ReportType, Description, EvidencePath, DateSubmitted, Status) 
                             VALUES
                             (@Email, @ReportedUser, @Type, @Desc, @Evidence, GETDATE(), 'Rejected')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", UserSession.Email ?? "unknown@user.com");
                        cmd.Parameters.AddWithValue("@ReportedUser", txtRelatedItem.Text.Trim());
                        cmd.Parameters.AddWithValue("@Type", cmbType.Text.Trim());
                        cmd.Parameters.AddWithValue("@Desc", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@Evidence", string.IsNullOrEmpty(selectedEvidencePath) ? (object)DBNull.Value : selectedEvidencePath);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearForm();
                LoadRecentReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting report: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void LoadRecentReports()
        {
            dtgRecent.Rows.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ReportCode, ReportType, DateSubmitted, Status 
                                     FROM AbuseReports 
                                     WHERE ReporterEmail = @Email 
                                     ORDER BY ReportID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", UserSession.Email ?? "");
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dtgRecent.Rows.Add(
                                    reader["ReportCode"].ToString(),
                                    reader["ReportType"].ToString(),
                                    Convert.ToDateTime(reader["DateSubmitted"]).ToString("MMM dd, yyyy"),
                                    reader["Status"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading recent reports: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            private void ClearForm()
            {
                cmbType.SelectedIndex = -1;
                txtDescription.Clear();
                txtRelatedItem.Clear();
                selectedEvidencePath = string.Empty;
                pnlUpload.BackgroundImage = null;

                foreach (Control c in pnlUpload.Controls)
                c.Visible = true;
            }

        private void btnTabView_Click(object sender, EventArgs e)
        {
            ReportAbuse viewReportsPage = new ReportAbuse();
            viewReportsPage.Dock = DockStyle.Fill;

            Control parentPanel = this.Parent;
            if (parentPanel != null)
            {
                parentPanel.Controls.Clear();
                parentPanel.Controls.Add(viewReportsPage);
            }
        }

        private void btnTabReport_Click(object sender, EventArgs e)
        {
            USER_DASHBOARD.UserReportAbuse submitReportPage = new USER_DASHBOARD.UserReportAbuse();
            submitReportPage.Dock = DockStyle.Fill;

            Control parentPanel = this.Parent;
            if (parentPanel != null)
            {
                parentPanel.Controls.Clear();
                parentPanel.Controls.Add(submitReportPage);
            }
        
        }
    }
    }

