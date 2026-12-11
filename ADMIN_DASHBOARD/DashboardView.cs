using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LostandFoundProject
{
    public partial class DashboardView : UserControl
    {
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";
        
        public DashboardView()
        {
            InitializeComponent();
            LoadAllRecords();
            LoadDashboardCounts();
            
        }
        public void LoadAllRecords()
        {
            // Make sure dtgRecentReports matches your DataGridView's exact (Name) in Designer
            dtgRecentReports.Rows.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ItemCode, ItemName, Category, DateReported, Status 
                                     FROM LostItems 
                                     ORDER BY ItemID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string status = reader["Status"].ToString();
                                string actionText = (status == "Approved" || status == "Claimed") ? "Verified" : "Pending";

                                dtgRecentReports.Rows.Add(
                                    reader["ItemCode"].ToString(),
                                    reader["ItemName"].ToString(),
                                    reader["Category"].ToString(),
                                    Convert.ToDateTime(reader["DateReported"]).ToString("MMM dd, yyyy"),
                                    status,
                                    actionText
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadDashboardCounts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    using (SqlCommand cmdLost = new SqlCommand("SELECT COUNT(*) FROM LostItems", conn))
                        lblTotalLost.Text = cmdLost.ExecuteScalar().ToString();

                    using (SqlCommand cmdFound = new SqlCommand("SELECT COUNT(*) FROM LostItems WHERE Status IN ('Approved', 'Claimed')", conn))
                        lblFoundItems.Text = cmdFound.ExecuteScalar().ToString();

                    using (SqlCommand cmdPending = new SqlCommand("SELECT COUNT(*) FROM Claims WHERE Status = 'Pending'", conn))
                        lblPendingClaims.Text = cmdPending.ExecuteScalar().ToString();

                    using (SqlCommand cmdReturned = new SqlCommand("SELECT COUNT(*) FROM Claims WHERE Status = 'Approved'", conn))
                        lblReturnedItems.Text = cmdReturned.ExecuteScalar().ToString();
                }
            }
            catch
            {
                // Ignore if counter labels aren't wired yet
            }
        }
        

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (this.FindForm() is Form1 mainForm)
            {
                mainForm.NavigateToLostItems();
            }

        }

        private void btnViewfound_Click(object sender, EventArgs e)
        {
            if (this.FindForm() is Form1 mainForm)
            {
                mainForm.NavigateToFoundItems();
            }
        }
    }
}

