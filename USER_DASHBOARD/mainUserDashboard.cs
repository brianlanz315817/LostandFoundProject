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

namespace LostandFoundProject.USER_DASHBOARD
{
    public partial class mainUserDashboard : UserControl
    {
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB;Integrated Security=True;TrustServerCertificate=True;";
        public mainUserDashboard()
        {
            InitializeComponent();
            LoadPostedItems();
        }
    

    public void LoadPostedItems(string searchText = "", string categoryFilter = "")
        {
            flpPostedItems.Controls.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ItemCode, ItemName, Category, LocationFound, DateReported, Description, PhotoPath 
                                FROM LostItems 
                                WHERE Status = 'Lost'
                                AND (@Search = '' OR ItemName LIKE '%' + @Search + '%' OR LocationFound LIKE '%' + @Search + '%')
                                AND (@Category = '' OR Category = @Category)
                                ORDER BY ItemID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", searchText.Trim());
                        cmd.Parameters.AddWithValue("@Category", categoryFilter == "All Categories" ? "" : categoryFilter);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                PostedItemCard card = new PostedItemCard();
                                card.Margin = new Padding(8); // Adds clean spacing between cards

                                card.SetItemData(
                                    reader["ItemCode"].ToString(),  
                                    reader["ItemName"].ToString(),
                                    reader["Category"].ToString(),
                                    reader["LocationFound"].ToString(),
                                    Convert.ToDateTime(reader["DateReported"]),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["PhotoPath"] == DBNull.Value ? string.Empty : reader["PhotoPath"].ToString()
                                );
                                card.ClaimClicked += (s, ev) =>
                                {
                                    SubmitClaimView claimPage = new SubmitClaimView();
                                    claimPage.LoadItemDetails(
                                        card.ItemCode,
                                        card.ItemName,
                                        card.Category,
                                        card.LocationFound,
                                        card.DateReported,
                                        card.Description,
                                        card.PhotoPath
                                    );

                                    // Switch the main dashboard content panel to SubmitClaimView
                                    if (this.FindForm() is User_dashboard parentDashboard)
                                    {
                                        parentDashboard.LoadPage(claimPage);
                                    }
                                };

                                flpPostedItems.Controls.Add(card);
                            }
                        }
                    }
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading posted items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
