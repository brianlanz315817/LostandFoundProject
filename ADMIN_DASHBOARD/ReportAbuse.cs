using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LostandFoundProject.ADMIN_DASHBOARD
{
    public partial class ReportAbuse : UserControl
    {
        private string connString = @"Data Source=.\SQLEXPRESS;Initial Catalog=LostandFoundClone;Integrated Security=True;TrustServerCertificate=True;";

        public ReportAbuse()
        {
            InitializeComponent();
            UpdateCounters();
            LoadOpenReports();
        }
        private void LoadOpenReports()
        {
            dtgReports.Rows.Clear(); // Match your DataGridView Name

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ReportCode, ReportType, Description, ReporterEmail, DateSubmitted, Status 
                                     FROM AbuseReports 
                                     WHERE Status = 'Appeal'
                                     ORDER BY ReportID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string statusDisplay = reader["Status"].ToString();

                                dtgReports.Rows.Add(
                                    reader["ReportCode"].ToString(),
                                    reader["ReportType"].ToString(),
                                    reader["Description"].ToString(), // Maps to 'Subject' column
                                    reader["ReporterEmail"].ToString(), // Maps to 'Reported by' column
                                    Convert.ToDateTime(reader["DateSubmitted"]).ToString("MMM dd, yyyy"),
                                    statusDisplay
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading open reports: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCounters()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlCommand cmdOpen = new SqlCommand("SELECT COUNT(*) FROM AbuseReports WHERE Status = 'Appeal'", conn))
                        lblOpen.Text = cmdOpen.ExecuteScalar().ToString();

                    using (SqlCommand cmdReview = new SqlCommand("SELECT COUNT(*) FROM AbuseReports WHERE Status = 'Under Review'", conn))
                        lblReview.Text = cmdReview.ExecuteScalar().ToString();

                    using (SqlCommand cmdResolved = new SqlCommand("SELECT COUNT(*) FROM AbuseReports WHERE Status IN ('Dismiss', 'Rejected', 'Resolved')", conn))
                        lblResolved.Text = cmdResolved.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating counters: " + ex.Message);
            }
        }

        private void btnOpenTab_Click(object sender, EventArgs e)
        {
            LoadOpenReports();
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

        private string selectedReportCode = string.Empty;
        private void dtgReports_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Get ReportCode (e.g., "RPT-001") from the first column of the clicked row
            selectedReportCode = dtgReports.Rows[e.RowIndex].Cells[0].Value?.ToString();

            if (!string.IsNullOrEmpty(selectedReportCode))
            {
                LoadReportDetails(selectedReportCode);
            }
        }

        private void LoadReportDetails(string reportCode)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ReportCode, ReportType, ReporterEmail, RelatedItemCode, Description 
                             FROM AbuseReports 
                             WHERE ReportCode = @ReportCode";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ReportCode", reportCode);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string type = reader["ReportType"].ToString();
                                string reporter = reader["ReporterEmail"].ToString();
                                string relatedItem = reader["RelatedItemCode"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["RelatedItemCode"].ToString())
                                    ? "None"
                                    : reader["RelatedItemCode"].ToString();
                                string description = reader["Description"].ToString();

                                // Update the two labels in your bottom card
                                lblDetailTitle.Text = $"{reportCode} • {type}";
                                lblDetailSub.Text = $"Reported by: {reporter} • Item: {relatedItem} • {description}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string currentTab = "Open";
        private void LoadReportsByTab(string tabName)
        {
            currentTab = tabName;
            dtgReports.Rows.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = string.Empty;

                    if (tabName == "Open")
                    {
                        query = @"SELECT ReportCode, ReportType, Description, ReporterEmail, DateSubmitted, Status 
                          FROM AbuseReports 
                          WHERE Status IN ('Pending', 'Open') 
                          ORDER BY ReportID DESC";
                    }
                    else if (tabName == "Under Review")
                    {
                        query = @"SELECT ReportCode, ReportType, Description, ReporterEmail, DateSubmitted, Status 
                          FROM AbuseReports 
                          WHERE Status = 'Under Review' 
                          ORDER BY ReportID DESC";
                    }
                    else if (tabName == "Resolved")
                    {
                        // Both 'Dismiss' and 'Rejected' appear under the Resolved tab
                        query = @"SELECT ReportCode, ReportType, Description, ReporterEmail, DateSubmitted, Status 
                          FROM AbuseReports 
                          WHERE Status IN ('Dismiss', 'Rejected', 'Resolved') 
                          ORDER BY ReportID DESC";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string rawStatus = reader["Status"].ToString();
                                string displayStatus = rawStatus == "Pending" ? "Open" : rawStatus;

                                dtgReports.Rows.Add(
                                    reader["ReportCode"].ToString(),
                                    reader["ReportType"].ToString(),
                                    reader["Description"].ToString(),
                                    reader["ReporterEmail"].ToString(),
                                    Convert.ToDateTime(reader["DateSubmitted"]).ToString("MMM dd, yyyy"),
                                    displayStatus
                                );
                            }
                        }
                    }
                }

                // Auto-select the first row in the bottom details card if available
                if (dtgReports.Rows.Count > 0)
                {
                    selectedReportCode = dtgReports.Rows[0].Cells[0].Value.ToString();
                    LoadReportDetails(selectedReportCode);
                }
                else
                {
                    selectedReportCode = string.Empty;
                    lblDetailTitle.Text = "No report selected";
                    lblDetailSub.Text = "Click a report row above to view its details.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reports: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateReportStatus(string newStatus, string successMessage)
        {
            if (string.IsNullOrEmpty(selectedReportCode))
            {
                MessageBox.Show("Please select a report from the table first.", "No Report Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "UPDATE AbuseReports SET Status = @Status WHERE ReportCode = @ReportCode";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@ReportCode", selectedReportCode);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(successMessage, "Status Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateCounters();
                LoadReportsByTab(currentTab); // Refresh the current tab so the moved item disappears from Open
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating report status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenTab_Click_1(object sender, EventArgs e)
        {
            LoadOpenReports();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            LoadReportsByTab("Under Review");
        }

        private void btnResolved_Click(object sender, EventArgs e)
        {
            LoadReportsByTab("Resolved");
        }

        private void btnDismiss_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedReportCode)) return;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"UPDATE AbuseReports 
                         SET Status = 'Dismissed' 
                         WHERE ReportedUser = (SELECT ReportedUser FROM AbuseReports WHERE ReportCode = @ReportCode)
                           AND Status IN ('Rejected', 'Acknowledged', 'Appeal')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReportCode", selectedReportCode);
                    cmd.ExecuteNonQuery();
                }
            }

            RefreshCurrentView();
        }

        private void btnUnderReview_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedReportCode)) return;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "UPDATE AbuseReports SET Status = 'Under Review' WHERE ReportCode = @ReportCode";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReportCode", selectedReportCode);
                    cmd.ExecuteNonQuery();
                }
            }

            RefreshCurrentView();
        }

        private void btnRejectWarn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedReportCode)) return;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "UPDATE AbuseReports SET Status = 'Rejected' WHERE ReportCode = @ReportCode";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReportCode", selectedReportCode);
                    cmd.ExecuteNonQuery();
                }
            }

            RefreshCurrentView();

        }
        private void RefreshCurrentView()
        {
            selectedReportCode = null;
            lblDetailTitle.Text = "No report selected";
            lblDetailSub.Text = "Click a report row above to view its details.";

            // Reload whichever tab is currently active (e.g., LoadOpenReports() if on Appeal Reports)
            LoadOpenReports();
            UpdateCounters();
        }
    }
}
