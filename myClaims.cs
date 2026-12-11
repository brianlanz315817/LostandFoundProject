using LostandFoundProject.USER_DASHBOARD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LostandFoundProject
{
    public partial class myClaims : UserControl
    {
        
        private int selectedClaimId = 0;
        public event EventHandler CardClicked;
        public myClaims()
        {
            InitializeComponent();
            
            this.Resize += (s, e) =>
            {
                Control rightPanel = flpMessages.Parent;
                if (rightPanel != null && rightPanel != this)
                {
                    rightPanel.Width = this.ClientSize.Width - rightPanel.Left - 25;
                    rightPanel.Height = this.ClientSize.Height - rightPanel.Top - 25;
                }

                flpMessages.Width = rightPanel.ClientSize.Width - (flpMessages.Left * 2);
                btnSend.Left = flpMessages.Right - btnSend.Width;
                txtReply.Width = btnSend.Left - txtReply.Left - 10;
            };
            LoadYourClaims();
            
        }
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";
        public void LoadYourClaims()
        {flpMessages.Visible = true;
            txtReply.Visible = true;
            btnSend.Visible = true
            ;
            flpMessages.BringToFront();
            txtReply.BringToFront();
            btnSend.BringToFront();
            flpClaimList.Controls.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // Fetches all claims for the logged-in user (no TOP 5 limit)
                    string query = @"SELECT ClaimID, ItemCode, ItemName, DateSubmitted, LocationFound, Status 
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
                                claimRow.Width = flpClaimList.ClientSize.Width - 25;
                                claimRow.Height = 60;
                                claimRow.Margin = new Padding(0, 0, 0, 8);

                                claimRow.SetClaimData(
                                    reader["ItemName"].ToString(),
                                    reader["DateSubmitted"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["DateSubmitted"]),
                                    reader["LocationFound"] == DBNull.Value ? "Tanza" : reader["LocationFound"].ToString(),
                                    reader["Status"] == DBNull.Value ? "Pending" : reader["Status"].ToString()
                                );

                                
                                string itemName = reader["ItemName"].ToString();
                                string itemCode = reader["ItemCode"] == DBNull.Value ? "" : reader["ItemCode"].ToString();
                                
                                int claimId = Convert.ToInt32(reader["ClaimID"]);
                                claimRow.Cursor = Cursors.Hand;
                                claimRow.Click += (s, e) => LoadClaimDetails(claimId);

                                claimRow.Cursor = Cursors.Hand;
                                claimRow.CardClicked += (s, e) =>
                                { 
                                    foreach (Control c in flpClaimList.Controls)
                                        c.BackColor = Color.White;
                                    claimRow.BackColor = Color.FromArgb(232, 245, 238);

                                    selectedClaimId = claimId;
                                    lblSelectedHeader.Text = $"{itemName} • Claim {itemCode}";
                                    LoadConversation(claimId);
                                };

                                flpClaimList.Controls.Add(claimRow);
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
        private void LoadConversation(int claimId)
        {
            flpMessages.Controls.Clear();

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
                                    Text = "No messages yet. Type a message below to start the conversation.",
                                    Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                                    ForeColor = Color.Gray,
                                    AutoSize = true,
                                    Margin = new Padding(15)
                                };
                                flpMessages.Controls.Add(lblEmpty);
                                return;
                            }

                            while (reader.Read())
                            {
                                string sender = reader["SenderRole"].ToString();
                                string text = reader["MessageText"].ToString();
                                DateTime sentAt = Convert.ToDateTime(reader["SentAt"]);

                                Panel bubble = new Panel
                                {
                                    Width = flpMessages.ClientSize.Width - 30,
                                    AutoSize = true,
                                    Padding = new Padding(12),
                                    Margin = new Padding(0, 0, 0, 10),
                                    BackColor = sender == "Admin"
                                        ? Color.FromArgb(240, 243, 245)
                                        : Color.FromArgb(232, 245, 238)
                                };

                                Label lblMeta = new Label
                                {
                                    Text = $"{(sender == "Admin" ? "Admin" : "You")} • {sentAt:MMM dd, h:mm tt}",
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
                                flpMessages.Controls.Add(bubble);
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
        private void LoadClaimDetails(int claimId)
        {
            // Ready for loading the selected claim's details and conversation on the right panel
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (selectedClaimId == 0)
            {
                MessageBox.Show("Please select a claim from the list first.", "No Claim Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReply.Text))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"INSERT INTO ClaimMessages (ClaimID, SenderRole, MessageText, SentAt) 
                                     VALUES (@ClaimID, 'User', @MessageText, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClaimID", selectedClaimId);
                        cmd.Parameters.AddWithValue("@MessageText", txtReply.Text.Trim());
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                txtReply.Clear();
                LoadConversation(selectedClaimId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending reply: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}

