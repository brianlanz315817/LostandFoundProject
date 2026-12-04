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

namespace LostandFoundProject
{
    using LostandFoundProject.USER_DASHBOARD;
    public partial class loginMain : UserControl
    {

        public loginMain()
        {
            InitializeComponent();
        }

        private void btnRegisterAcc_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is Login loginForm)
            {
                loginForm.LoadPage(new UserRegistration());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string selectedRole = rbAdmin.Checked ? "Administrator" : "User";

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your email and password.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND Password = @Password AND Role = @Role";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Role", selectedRole);

                    int match = (int)cmd.ExecuteScalar();

                    if (match > 0)
                    {
                        // ---> PUT THE CODE RIGHT HERE <---
                        if (selectedRole == "Administrator")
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
                        // ---------------------------------
                    }
                    else
                    {
                        MessageBox.Show("Invalid email, password, or selected role.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void rbAdmin_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAdmin.Checked)
            {
                rbUser.Checked = false;
            }
        }

        private void rbUser_CheckedChanged(object sender, EventArgs e)
        {
            if (rbUser.Checked)
            {
                rbAdmin.Checked = false;
            }
        }
    }
}

