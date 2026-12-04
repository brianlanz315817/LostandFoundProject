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
    public partial class Login : Form
    {
        public void LoadPage(UserControl page)
        {
            pnlMainLogin.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlMainLogin.Controls.Add(page);
            page.BringToFront();
        }
        
        public Login()
        {
            InitializeComponent();
            
        }

        private void Login_Load(object sender, EventArgs e)
        {
            LoadPage(new loginMain());

        }

        
    }
}
