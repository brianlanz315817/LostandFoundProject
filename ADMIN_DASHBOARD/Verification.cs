using LostandFoundProject.ADMIN_DASHBOARD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LostandFoundProject
{
    public partial class Verification : UserControl
    {
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";
        private string currentFilter = "Pending";

        public Verification()
        {
            InitializeComponent();
            LoadClaims("Pending");

        }
        private void LoadClaims(string status)
        {
            currentFilter = status;
            dtgClaims.Rows.Clear();

            txtItem.Clear();
            txtClaimnant.Clear();
            txtProof.Clear();
            picClaimProof.Image = null;

            UpdateTabHighlight(status);
            bool isPending = (status == "Pending");
            button13.Enabled = isPending;
            button14.Enabled = isPending;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ClaimCode, ItemCode, ItemName, ClaimantName, DateSubmitted, ProofPhotoPath, Status 
                                     FROM Claims 
                                     WHERE Status = @Status 
                                     ORDER BY ClaimID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string claimCode = reader["ClaimCode"].ToString();
                                string itemCode = reader["ItemCode"].ToString();
                                string itemName = reader["ItemName"].ToString();
                                string claimant = reader["ClaimantName"].ToString();
                                string dateSubmitted = Convert.ToDateTime(reader["DateSubmitted"]).ToString("MMM dd, yyyy");
                                string proofPath = reader["ProofPhotoPath"] == DBNull.Value ? string.Empty : reader["ProofPhotoPath"].ToString();
                                string claimStatus = reader["Status"].ToString();

                                int rowIndex = dtgClaims.Rows.Add(claimCode, itemName, claimant, dateSubmitted, claimStatus);
                                dtgClaims.Rows[rowIndex].Tag = new string[] { itemCode, proofPath };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading claims: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateTabHighlight(string activeStatus)
        {
            btnPendings.BackColor = Color.FromArgb(209, 232, 255);
            btnPendings.ForeColor = Color.Black;

            btnApproved.BackColor = Color.FromArgb(212, 244, 221);
            btnApproved.ForeColor = Color.Black;

            btnReject.BackColor = Color.FromArgb(248, 206, 204);
            btnReject.ForeColor = Color.Black;

            if (activeStatus == "Pending")
            {
                btnPendings.BackColor = Color.FromArgb(41, 128, 185);
                btnPendings.ForeColor = Color.White;
            }
            else if (activeStatus == "Approved")
            {
                btnApproved.BackColor = Color.FromArgb(39, 174, 96);
                btnApproved.ForeColor = Color.White;
            }
            else if (activeStatus == "Rejected")
            {
                btnReject.BackColor = Color.FromArgb(192, 57, 43);
                btnReject.ForeColor = Color.White;
            }
        }
         
        private void button13_Click(object sender, EventArgs e)
        {
            if (dtgClaims.CurrentRow == null) return;

            string claimCode = dtgClaims.CurrentRow.Cells[0].Value.ToString();
            string[] extraData = dtgClaims.CurrentRow.Tag as string[];
            string itemCode = extraData != null ? extraData[0] : string.Empty;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // 1. Mark the claim as 'Approved' (shows under the Approved button tab)
                    string queryClaim = "UPDATE Claims SET Status = 'Approved' WHERE ClaimCode = @ClaimCode";
                    using (SqlCommand cmd1 = new SqlCommand(queryClaim, conn))
                    {
                        cmd1.Parameters.AddWithValue("@ClaimCode", claimCode);
                        cmd1.ExecuteNonQuery();
                    }

                    // 2. Mark the item as 'Approved' / 'Claimed' in LostItems (shows on Dashboard & Found Items page)
                    if (!string.IsNullOrEmpty(itemCode))
                    {
                        string queryItem = "UPDATE LostItems SET Status = 'Approved' WHERE ItemCode = @ItemCode";
                        using (SqlCommand cmd2 = new SqlCommand(queryItem, conn))
                        {
                            cmd2.Parameters.AddWithValue("@ItemCode", itemCode);
                            cmd2.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Item approved and recorded across all pages!", "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the current tab (and clears the bottom Claim Details boxes)
                LoadClaims(currentFilter);
                txtItem.Clear();
                txtClaimnant.Clear();
                txtProof.Clear();
                picClaimProof.Image = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error approving claim: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (dtgClaims.CurrentRow == null) return;

            string claimCode = dtgClaims.CurrentRow.Cells[0].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Claims SET Status = 'Rejected' WHERE ClaimCode = @ClaimCode", conn);
                cmd.Parameters.AddWithValue("@ClaimCode", claimCode);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Claim Rejected.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadClaims(currentFilter);   
        }

        private void dtgClaims_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dtgClaims.Rows[e.RowIndex];
            txtItem.Text = row.Cells[1].Value?.ToString();      // Match your Item TextBox name
            txtClaimnant.Text = row.Cells[2].Value?.ToString();  // Match your Claimant TextBox name

            string[] extraData = row.Tag as string[];
            string proofPath = extraData != null ? extraData[1] : string.Empty;

            if (!string.IsNullOrEmpty(proofPath) && File.Exists(proofPath))
            {
                txtProof.Text = "Uploaded Photo";               // Match your Proof TextBox name
                picClaimProof.Image = Image.FromFile(proofPath);      // Match your PictureBox name
                picClaimProof.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                txtProof.Text = "No photo uploaded";
                picClaimProof.Image = null;
            }
        }

        private void btnPendings_Click(object sender, EventArgs e)
        {
            LoadClaims("Pending");
        }

        private void btnApproved_Click_1(object sender, EventArgs e)
        {
            LoadClaims("Approved");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            LoadClaims("Rejected");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (dtgClaims.CurrentRow == null)
            {
                MessageBox.Show("Please select a claim from the table first.", "No Claim Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string selectedClaimCode = dtgClaims.CurrentRow.Cells[0].Value?.ToString();

            // Replace 'RequestMoreInfo' with the exact class name of your Request More Info UserControl
            RequestInfocs infoPage = new RequestInfocs(selectedClaimCode);
            infoPage.Dock = DockStyle.Fill;

            Control parentPanel = this.Parent;
            if (parentPanel != null)
            {
                parentPanel.Controls.Clear();
                parentPanel.Controls.Add(infoPage);
            }
        }
    }
}
                

    

       
