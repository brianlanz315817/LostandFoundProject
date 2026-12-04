using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LostandFoundProject.USER_DASHBOARD
{
    public partial class logout2 : UserControl
    {
        public logout2()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Login loginScreen = new Login();
                Form currentDashboard = this.ParentForm; // Gets Form1 or User_dashboard

                if (currentDashboard != null)
                {
                    loginScreen.FormClosed += (s, args) => currentDashboard.Close();
                    loginScreen.Show();
                    currentDashboard.Hide();
                }
            }
        }
    }
}
