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
    public partial class FoundItems : UserControl
    {
        public FoundItems()
        {
            InitializeComponent();
            LoadApprovedFoundItems();
        }
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";

        public void LoadFoundItems()
        {
            dtgFoundItems.Rows.Clear(); // Replace dtgFoundItems with your DataGridView's (Name)

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ItemCode, ItemName, DateReported, Status 
                             FROM LostItems 
                             WHERE Status = 'Approved'
                             ORDER BY ItemID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dtgFoundItems.Rows.Add(
                                    reader["ItemCode"].ToString(),
                                    reader["ItemName"].ToString(),
                                    Convert.ToDateTime(reader["DateReported"]).ToString("MMM dd, yyyy"),
                                    reader["Status"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading found items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadApprovedFoundItems()
        {
            // Replace dtgFoundItems with your DataGridView's exact (Name)
            dtgFoundItems.Rows.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // Pulls every record from the Approved tab in Claim Verification
                    string query = @"SELECT ItemCode, ItemName, DateSubmitted, Status 
                                     FROM Claims 
                                     WHERE Status = 'Approved' 
                                     ORDER BY ClaimID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string itemCode = reader["ItemCode"].ToString();
                                string itemName = reader["ItemName"].ToString();
                                string dateFound = Convert.ToDateTime(reader["DateSubmitted"]).ToString("MMM dd, yyyy");
                                string status = reader["Status"].ToString();

                                // Populates your 4 columns: ID, Item Name, Date Found, Status
                                dtgFoundItems.Rows.Add(itemCode, itemName, dateFound, status);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading approved found items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
        
  
