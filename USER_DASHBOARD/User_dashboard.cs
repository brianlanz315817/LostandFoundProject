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
    public partial class User_dashboard : Form
    {
        
        public User_dashboard()
        {
            InitializeComponent();
            
        }
        
        
    

        public void LoadPage(UserControl page)
        {
            pnlUserContent.Controls.Clear(); // Match your white panel's (Name)
            page.Dock = DockStyle.Fill;
            pnlUserContent.Controls.Add(page);
            page.BringToFront();
        }

        private void User_dashboard_Load(object sender, EventArgs e)
        {
            // Loads your User Dashboard view immediately when the User logs in
            LoadPage(new mainUserDashboard());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadPage(new mainUserDashboard());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoadPage(new logout2());
        }

        private void User_dashboard_Load_1(object sender, EventArgs e)
        {
            LoadPage(new mainUserDashboard());
        }

        private void btnClaimingItem_Click(object sender, EventArgs e)
        {
            LoadPage(new SubmitClaimView());
        }

        private void btnFoundItem_Click(object sender, EventArgs e)
        {
            myClaims claimsPage = new myClaims();
            claimsPage.Dock = DockStyle.Fill;

            // Replace 'pnlMainContent' with the actual Name of your white panel on the right
            pnlUserContent.Controls.Clear();
            pnlUserContent.Controls.Add(claimsPage);
        }

        private void btnAIAssisstant_Click(object sender, EventArgs e)
        {
            AiAssisstant aiPage = new AiAssisstant();
            aiPage.Dock = DockStyle.Fill;

            pnlUserContent.Controls.Clear();
            pnlUserContent.Controls.Add(aiPage);
        }
    }
}
