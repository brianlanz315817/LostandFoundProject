using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using LostandFoundProject.USER_DASHBOARD;

namespace LostandFoundProject
{
    public partial class loginMain : UserControl
    {

        public loginMain()
        {
            InitializeComponent();
        }

        private void btnRegisterAcc_Click(object sender, EventArgs e)
        {
            if(this.ParentForm is Login loginForm)
            {
                loginForm.LoadPage(new UserRegistration());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your email and password.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT Role, FullName, ContactNumber FROM Users WHERE Email = @Email AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);

                        // Use ExecuteReader instead of ExecuteScalar to read all 3 columns
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string userRole = reader["Role"].ToString().Trim();

                                // Save logged-in user details globally
                                UserSession.Email = email;
                                UserSession.FullName = reader["FullName"] == DBNull.Value ? "" : reader["FullName"].ToString().Trim();
                                UserSession.ContactNumber = reader["ContactNumber"] == DBNull.Value ? "" : reader["ContactNumber"].ToString().Trim();

                                if (userRole.Equals("Administrator", StringComparison.OrdinalIgnoreCase))
                                {
                                    Form1 adminDash = new Form1();
                                    adminDash.FormClosed += (s, args) => this.ParentForm?.Close();
                                    adminDash.Show();
                                }
                                else
                                {
                                    User_dashboard userDash = new User_dashboard();
                                    userDash.FormClosed += (s, args) => this.ParentForm?.Close();
                                    userDash.Show();
                                }
                                this.ParentForm?.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

