using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.Data.SqlClient;
    
namespace LostandFoundProject.USER_DASHBOARD
{
    public partial class SubmitClaimView : UserControl
    {
        public SubmitClaimView()
        {
            InitializeComponent();
            txtFullName.Text = UserSession.FullName ?? "";
            txtEmail.Text = UserSession.Email ?? "";
            txtContactNumber.Text = UserSession.ContactNumber ?? "";
        }
        public SubmitClaimView(string preselectedItemCode) : this()
        {
            if (string.IsNullOrWhiteSpace(preselectedItemCode)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT * FROM LostItems WHERE ItemCode = @ItemCode";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemCode", preselectedItemCode);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string itemCode = reader["ItemCode"].ToString();
                                string itemName = reader["ItemName"].ToString();
                                string category = reader["Category"] == DBNull.Value ? "" : reader["Category"].ToString();
                                string location = reader["LocationFound"] == DBNull.Value ? "" : reader["LocationFound"].ToString();
                                
                                string description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString();


                                // Safely detect whether your photo column is PhotoPath or ImagePath
                                DateTime dateFound = DateTime.Now;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string col = reader.GetName(i);
                                    if (col.Equals("DateFound", StringComparison.OrdinalIgnoreCase) ||
                                        col.Equals("DateReported", StringComparison.OrdinalIgnoreCase) ||
                                        col.Equals("DateSubmitted", StringComparison.OrdinalIgnoreCase) ||
                                        col.Equals("DatePosted", StringComparison.OrdinalIgnoreCase))
                                    {
                                        if (reader[col] != DBNull.Value)
                                            dateFound = Convert.ToDateTime(reader[col]);
                                        break;
                                    }
                                }

                                string photoPath = string.Empty;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string col = reader.GetName(i);
                                    if (col.Equals("PhotoPath", StringComparison.OrdinalIgnoreCase) ||
                                        col.Equals("ImagePath", StringComparison.OrdinalIgnoreCase))
                                    {
                                        photoPath = reader[col] == DBNull.Value ? "" : reader[col].ToString();
                                        break;
                                    }
                                }

                                LoadItemDetails(itemCode, itemName, category, location, dateFound, description, photoPath);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading item details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadItemDetails(string itemCode, string itemName, string category, string location, DateTime dateFound, string description, string photoPath)
        {
            // Match these control names to your TextBoxes and PictureBox in SubmitClaimView.cs [Design]
            txtItemID.Text = itemCode;
            txtItemName.Text = itemName;
            txtCategory.Text = category;
            txtLocation.Text = location;
            txtDate.Text = dateFound.ToString("MMM dd, yyyy");
            txtDescription.Text = description;

            if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
            {
                picItemImage.Image = Image.FromFile(photoPath);
                picItemImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";
        private string proofPhotoPath = string.Empty;

        private void picProof_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Upload Proof of Ownership";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    proofPhotoPath = ofd.FileName;

                    picProof.BackgroundImage = Image.FromFile(proofPhotoPath);
                    picProof.BackgroundImageLayout = ImageLayout.Zoom;
                }
            }
        }
        private void btnSubmitClaim_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemID.Text))
            {
                MessageBox.Show("Please select an item from the Dashboard first.", "Missing Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please complete your Full Name, Email Address, and Contact Number.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"INSERT INTO Claims (ItemCode, ItemName, LocationFound, ClaimantName, EmailAddress, ContactNumber, ProofPhotoPath, Status, DateSubmitted)
                             VALUES (@ItemCode, @ItemName, @LocationFound, @ClaimantName, @EmailAddress, @ContactNumber, @ProofPhotoPath, 'Pending', GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemCode", txtItemID.Text.Trim());
                        cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text.Trim());
                        cmd.Parameters.AddWithValue("@LocationFound", txtLocation.Text.Trim());
                        cmd.Parameters.AddWithValue("@ClaimantName", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@EmailAddress", !string.IsNullOrEmpty(UserSession.Email) ? UserSession.Email : txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@ProofPhotoPath", string.IsNullOrEmpty(proofPhotoPath) ? (object)DBNull.Value : proofPhotoPath);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Return to the User Dashboard so LoadMyClaims() refreshes automatically
                if (this.FindForm() is User_dashboard parentDashboard)
                {
                    parentDashboard.LoadPage(new mainUserDashboard());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting claim: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            picProof.BackgroundImage = null;
            proofPhotoPath = string.Empty;
        }

        
    }
}
