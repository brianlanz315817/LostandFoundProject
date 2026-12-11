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
    public partial class Form1 : Form
    {
        public void LoadPage(UserControl page)
        {
            pnlMainContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(page);
            page.BringToFront();
        }
        public void NavigateToLostItems()
        {
            btnLostItem_Click_1(this, EventArgs.Empty);
        }

        public void NavigateToFoundItems()
        {
            btnFoundItem_Click_1(this, EventArgs.Empty); 
        }

        private readonly Color sidebarDefaultColor = Color.FromArgb(11, 59, 43);   
        private readonly Color sidebarActiveColor = Color.FromArgb(31, 117, 83);

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadView(new DashboardView(), btnDashboard);
        }
        private void LoadView(UserControl selectedView, Button activeButton)
        {
            
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = sidebarDefaultColor;
                }
            }

            // 2. Highlight the clicked button
            if (activeButton != null)
            {
                activeButton.BackColor = sidebarActiveColor;
            }

            // 3. Clear old screen and load the new UserControl
            pnlMainContent.Controls.Clear();
            selectedView.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(selectedView);
            selectedView.Visible = true;
            selectedView.BringToFront();
        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            LoadView(new DashboardView(), btnDashboard);
        }

        private void btnLostItem_Click_1(object sender, EventArgs e)
        {
            LoadView(new LostItems(), btnLostItem);
        }

        private void btnFoundItem_Click_1(object sender, EventArgs e)
        {
            LoadView(new FoundItems(), btnFoundItem);    
        }

        private void btnVerifications_Click_1(object sender, EventArgs e)
        {
            LoadView(new Verification(), btnVerifications);
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            LoadView(new Logout(), btnLogout);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {

            LoadView(new USER_DASHBOARD.UserReportAbuse(), btnReports);

                
        }
    }
}
