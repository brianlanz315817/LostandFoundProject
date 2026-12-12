using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LostandFoundProject
{
    public partial class UserTrackReport : UserControl
    {
        string connString = @"Data Source=.\SQLEXPRESS;Initial Catalog=LostandFoundClone;Integrated Security=True";

      
        private string currentReportId = null;
        private string currentUsername;
        public UserTrackReport(string loggedInUsername = "")
        {
            InitializeComponent();
            currentUsername = loggedInUsername;

            
            if (!this.DesignMode && !string.IsNullOrEmpty(currentUsername))
            {
                FetchActiveNotice();
            }
        }

        public void FetchActiveNotice()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // 1. Count all active warnings for this user that haven't been dismissed by Admin
                    int activeWarnings = 0;
                    string countQuery = @"SELECT COUNT(*) FROM AbuseReports 
                                  WHERE ReportedUser = @Email AND Status IN ('Rejected', 'Acknowledged', 'Appeal')";
                    using (SqlCommand countCmd = new SqlCommand(countQuery, conn))
                    {
                        countCmd.Parameters.AddWithValue("@Email", currentUsername);
                        activeWarnings = (int)countCmd.ExecuteScalar();
                    }

                    // 2. Fetch the newest unacknowledged notice and its evidence image
                    string noticeQuery = @"SELECT TOP 1 ReportCode, ReportType, Description, EvidencePath, DateSubmitted 
                                   FROM AbuseReports 
                                   WHERE ReportedUser = @Email AND Status = 'Rejected' 
                                   ORDER BY ReportID DESC";

                    using (SqlCommand cmd = new SqlCommand(noticeQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", currentUsername);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                currentReportId = reader["ReportCode"].ToString();
                                string reportType = reader["ReportType"].ToString();
                                string reason = reader["Description"].ToString();
                                string date = Convert.ToDateTime(reader["DateSubmitted"]).ToString("MMM dd, yyyy");
                                string evidencePath = reader["EvidencePath"] != DBNull.Value ? reader["EvidencePath"].ToString() : "";

                                LoadUserNotice(currentReportId, reportType, date, reason, activeWarnings);

                                if (!string.IsNullOrEmpty(evidencePath) && System.IO.File.Exists(evidencePath))
                                {
                                    picEvidence.Image = Image.FromFile(evidencePath);
                                    picEvidence.Visible = true;
                                }
                                else
                                {
                                    picEvidence.Image = null;
                                }
                            }
                            else
                            {
                                currentReportId = null;
                                LoadUserNotice("—", "Claimed Items", "—", "No notice from admin!", activeWarnings);
                                picEvidence.Image = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading notice: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAppealDecision_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentReportId)) return;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "UPDATE AbuseReports SET Status = 'Appeal' WHERE ReportCode = @ReportCode";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReportCode", currentReportId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Your appeal has been submitted to the Admin.", "Appeal Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FetchActiveNotice();
        }
        private void btnUnderstand_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentReportId))
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE AbuseReports SET Status = 'Acknowledged' WHERE ReportCode = @ReportCode";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ReportCode", currentReportId);
                        cmd.ExecuteNonQuery();
                    }
                }

                FetchActiveNotice();
            }
        }


        private void pnlAlertBanner_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel pnl)
            {
                using (Pen redPen = new Pen(Color.FromArgb(217, 136, 128), 1))
                    e.Graphics.DrawRectangle(redPen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }
            

        private void pnlAdminNotice_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel pnl)
            {
                using (Pen grayPen = new Pen(Color.FromArgb(218, 222, 220), 1))
                    e.Graphics.DrawRectangle(grayPen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }
        public void LoadUserNotice(string claimId, string itemName, string dateIssued,
                            string adminReason, int warningLevel)
        {
            Color activeRed = Color.FromArgb(192, 57, 43);
            Color inactiveGray = Color.FromArgb(224, 228, 226);

            bool hasNotice = !string.IsNullOrEmpty(currentReportId);

            lblClaimSubtitle.Text = hasNotice ? $"{claimId} · {itemName} · {dateIssued}" : "Claimed Items";
            lblReasonText.Text = adminReason;

            pnlWarn1.BackColor = warningLevel >= 1 ? activeRed : inactiveGray;
            pnlWarn2.BackColor = warningLevel >= 2 ? activeRed : inactiveGray;
            pnlWarn3.BackColor = warningLevel >= 3 ? activeRed : inactiveGray;

            btnUnderstand.Enabled = hasNotice;
            btnAppealDecision.Enabled = hasNotice;

            lblAlertTitle.Text = hasNotice
            ? "Your claim was rejected and a warning was issued"
    :         "No notice from admin!";
        }

        private void picEvidence_Click(object sender, EventArgs e)
        {

        }
    }
}

