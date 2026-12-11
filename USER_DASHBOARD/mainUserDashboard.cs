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
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";
        private bool isSearchPlaceholder = true;
        public mainUserDashboard()
        {
            InitializeComponent();
            LoadPostedItems();
            LoadMyClaims();
            SetupSearchBox();

            cmbCat.Items.AddRange(new object[]
            {
                "All","Electronics & Gadgets", "Wallets & Bags", "IDs & Cards", "Keys & Keychains", "Clothing & Footwear", "Jewelry & Accessories",
                "Books & School Supplies", "Documents & Papers", "Personal Items", "Sports & Musical Gea", "Others"
            });
            cmbCat.SelectedIndex = 0;
        }
        private void SetupSearchBox()
        {
            txtSearch.Text = "Search items"; // Replace 'txtSearch' with your search TextBox's Name
            txtSearch.ForeColor = Color.Gray;

            txtSearch.Enter += (s, e) =>
            {
                if (isSearchPlaceholder)
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                    isSearchPlaceholder = false;
                }
            };

            txtSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    isSearchPlaceholder = true;
                    txtSearch.Text = "Search items";
                    txtSearch.ForeColor = Color.Gray;
                }
            };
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

        public void LoadMyClaims()
        {
            flpMyClaims.Controls.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // Adjust column/table names if your Claims table uses slightly different names
                    string query = @"SELECT TOP 5 ItemName, DateSubmitted, LocationFound, Status 
                        FROM Claims 
                        WHERE (@Email = '' OR EmailAddress = @Email)
                        ORDER BY ClaimID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", UserSession.Email ?? "");
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                MyClaimItems claimRow = new MyClaimItems();
                                claimRow.Width = flpMyClaims.ClientSize.Width - 80;
                                claimRow.Height = 60;
                                claimRow.Margin = new Padding(0, 0, 0, 8);

                                claimRow.SetClaimData(
                                    reader["ItemName"].ToString(),
                                    reader["DateSubmitted"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["DateSubmitted"]),
                                    reader["LocationFound"] == DBNull.Value ? "Tanza" : reader["LocationFound"].ToString(),
                                    reader["Status"] == DBNull.Value ? "Pending" : reader["Status"].ToString()
                                );

                                flpMyClaims.Controls.Add(claimRow);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading your claims: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            FilterPostedItems();

            if (isSearchPlaceholder) return;

            string keyword = txtSearch.Text.Trim().ToLower();

            foreach (Control card in flpPostedItems.Controls) // Replace 'flpItems' with your FlowLayoutPanel Name
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    card.Visible = true;
                    continue;
                }

                bool matchFound = false;
                foreach (Control child in card.Controls)
                {
                    if (child is Label lbl && lbl.Text.ToLower().Contains(keyword))
                    {
                        matchFound = true;
                        break;
                    }
                }
                card.Visible = matchFound;
            }
        }
        private void cmbCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterPostedItems();
        }
        private void FilterPostedItems()
        {
            string keyword = isSearchPlaceholder ? "" : txtSearch.Text.Trim().ToLower();
            string selectedCategory = (cmbCat.SelectedIndex > 0) ? cmbCat.Text.Trim().ToLower() : "";

            foreach (Control card in flpPostedItems.Controls)
            {
                bool matchesKeyword = string.IsNullOrEmpty(keyword) || ControlContainsText(card, keyword);
                bool matchesCategory = string.IsNullOrEmpty(selectedCategory) || ControlContainsText(card, selectedCategory);

                card.Visible = matchesKeyword && matchesCategory;
            }
        }
        private bool ControlContainsText(Control parent, string text)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is Label lbl && lbl.Text.ToLower().Contains(text))
                    return true;

                if (child.HasChildren && ControlContainsText(child, text))
                    return true;
            }
            return false;
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (this.FindForm() is User_dashboard parentDashboard)
            {
                parentDashboard.LoadPage(new myClaims());
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            AiAssisstant aiPage = new AiAssisstant();
            aiPage.Dock = DockStyle.Fill;

            // If Quick Actions is inside mainUserDashboard (a child UserControl of User_dashboard):
            if (this.FindForm() is User_dashboard parentDashboard)
            {
                parentDashboard.LoadPage(aiPage);
            }
            // Fallback if Quick Actions is directly on User_dashboard:
            else if (this.Parent != null)
            {
                this.Parent.Controls.Clear();
                this.Parent.Controls.Add(aiPage);
            }
        }

        
    }
    
    public static class UserSession
    {
        public static string Email { get; set; }
        public static string FullName { get; set; }
        public static string ContactNumber { get; set; }

    }
}
