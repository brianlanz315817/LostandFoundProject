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

namespace LostandFoundProject.ADMIN_DASHBOARD
{
    public partial class RequestInfocs : UserControl
    {
        private int selectedClaimId = 0;
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";
        public RequestInfocs()
        {
            InitializeComponent();
            this.Resize += (s, e) =>
            {
                Control rightPanel = flpAdminMessages.Parent;
                if (rightPanel != null && rightPanel != this)
                {
                    rightPanel.Width = this.ClientSize.Width - rightPanel.Left - 25;
                    rightPanel.Height = this.ClientSize.Height - rightPanel.Top - 25;
                }

                flpAdminMessages.Width = rightPanel.ClientSize.Width - (flpAdminMessages.Left * 2);
                btnAdminSend.Left = flpAdminMessages.Right - btnAdminSend.Width;
                txtAdminReply.Width = btnAdminSend.Left - txtAdminReply.Left - 10;
            };

            LoadPendingClaims();

        }

        private void btnAdminSend_Click(object sender, EventArgs e)
        {
            if (selectedClaimId == 0)
            {
                MessageBox.Show("Please select a pending claim first.", "No Claim Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAdminReply.Text))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"INSERT INTO ClaimMessages (ClaimID, SenderRole, MessageText, SentAt) 
                                     VALUES (@ClaimID, 'Admin', @MessageText, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClaimID", selectedClaimId);
                        cmd.Parameters.AddWithValue("@MessageText", txtAdminReply.Text.Trim());
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                txtAdminReply.Clear();
                LoadConversation(selectedClaimId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending message: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        public RequestInfocs(string preselectedClaimCode) : this()
        {
            if (string.IsNullOrEmpty(preselectedClaimCode)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ClaimID, ItemCode, ItemName, EmailAddress 
                             FROM Claims 
                             WHERE ClaimCode = @ClaimCode";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClaimCode", preselectedClaimCode);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                selectedClaimId = Convert.ToInt32(reader["ClaimID"]);
                                string itemName = reader["ItemName"].ToString();
                                string itemCode = reader["ItemCode"] == DBNull.Value ? "" : reader["ItemCode"].ToString();
                                string email = reader["EmailAddress"] == DBNull.Value ? "Unknown User" : reader["EmailAddress"].ToString();

                                lblAdminSelectedHeader.Text = $"{itemName} • Claim {itemCode} ({email})";
                                LoadConversation(selectedClaimId);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening claim conversation: " + ex.Message);
            }
        }

            private void LoadConversation(int claimId)
        {
            flpAdminMessages.Controls.Clear(); // Replace with your admin FlowLayoutPanel name if different

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT SenderRole, MessageText, SentAt 
                             FROM ClaimMessages 
                             WHERE ClaimID = @ClaimID 
                             ORDER BY SentAt ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClaimID", claimId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                Label lblEmpty = new Label
                                {
                                    Text = "No messages yet. Ask the claimant for more details below.",
                                    Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                                    ForeColor = Color.Gray,
                                    AutoSize = true,
                                    Margin = new Padding(15)
                                };
                                flpAdminMessages.Controls.Add(lblEmpty);
                                return;
                            }

                            while (reader.Read())
                            {
                                string sender = reader["SenderRole"].ToString();
                                string text = reader["MessageText"].ToString();
                                DateTime sentAt = Convert.ToDateTime(reader["SentAt"]);

                                Panel bubble = new Panel
                                {
                                    Width = flpAdminMessages.ClientSize.Width - 30,
                                    AutoSize = true,
                                    Padding = new Padding(12),
                                    Margin = new Padding(0, 0, 0, 10),
                                    BackColor = sender == "Admin"
                                        ? Color.FromArgb(232, 245, 238)
                                        : Color.FromArgb(240, 243, 245)
                                };

                                Label lblMeta = new Label
                                {
                                    Text = $"{(sender == "Admin" ? "You (Admin)" : "Claimant")} • {sentAt:MMM dd, h:mm tt}",
                                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                                    ForeColor = Color.DimGray,
                                    AutoSize = true,
                                    Location = new Point(12, 10)
                                };

                                Label lblBody = new Label
                                {
                                    Text = text,
                                    Font = new Font("Segoe UI", 9.5f),
                                    ForeColor = Color.Black,
                                    MaximumSize = new Size(bubble.Width - 24, 0),
                                    AutoSize = true,
                                    Location = new Point(12, 30)
                                };

                                bubble.Controls.Add(lblMeta);
                                bubble.Controls.Add(lblBody);
                                flpAdminMessages.Controls.Add(bubble);
                            }
                            if (flpAdminMessages.Controls.Count > 0)
                            {
                                flpAdminMessages.ScrollControlIntoView(flpAdminMessages.Controls[flpAdminMessages.Controls.Count - 1]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading messages: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }
        public void LoadPendingClaims()
        {
            // IMPORTANT: Replace 'flpAdminClaimList' if your left FlowLayoutPanel has a different Name in Design View
            flpPendingClaimList.Controls.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT ClaimID, ItemCode, ItemName, EmailAddress, DateSubmitted, LocationFound 
                                     FROM Claims 
                                     WHERE Status = 'Pending'
                                     ORDER BY ClaimID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                MyClaimItems claimRow = new MyClaimItems();
                                claimRow.Width = flpPendingClaimList.ClientSize.Width - 25;
                                claimRow.Height = 60;
                                claimRow.Margin = new Padding(0, 0, 0, 8);

                                string itemName = reader["ItemName"].ToString();
                                string itemCode = reader["ItemCode"] == DBNull.Value ? "" : reader["ItemCode"].ToString();
                                string email = reader["EmailAddress"] == DBNull.Value ? "Unknown User" : reader["EmailAddress"].ToString();
                                int claimId = Convert.ToInt32(reader["ClaimID"]);

                                claimRow.SetClaimData(
                                    itemName,
                                    reader["DateSubmitted"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["DateSubmitted"]),
                                    reader["LocationFound"] == DBNull.Value ? "Tanza" : reader["LocationFound"].ToString(),
                                    "Pending"
                                );

                                claimRow.Cursor = Cursors.Hand;
                                claimRow.CardClicked += (s, e) =>
                                {
                                    foreach (Control c in flpPendingClaimList.Controls)
                                        c.BackColor = Color.White;
                                    claimRow.BackColor = Color.FromArgb(232, 245, 238);

                                    selectedClaimId = claimId;
                                    lblAdminSelectedHeader.Text = $"{itemName} • Claim {itemCode} ({email})";
                                    LoadConversation(claimId);
                                };

                                flpPendingClaimList.Controls.Add(claimRow);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading pending claims: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Verification verificationPage = new Verification();
            verificationPage.Dock = DockStyle.Fill;

            Control parentPanel = this.Parent;
            if (parentPanel != null)
            {
                parentPanel.Controls.Clear();
                parentPanel.Controls.Add(verificationPage);
            }
        }
    }
}
