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
    public partial class MyClaimItems : UserControl
    {
        public event EventHandler CardClicked;

        public MyClaimItems()
        {
            InitializeComponent();
            this.Click += (s, e) => CardClicked?.Invoke(this, e);
            lblItemName.Click += (s, e) => CardClicked?.Invoke(this, e);
            lblDetails.Click += (s, e) => CardClicked?.Invoke(this, e);
            lblStatus.Click += (s, e) => CardClicked?.Invoke(this, e);
        }
        public void SetClaimData(string itemName, DateTime dateSubmitted, string location, string status)
        {
            lblItemName.Text = itemName;
            lblDetails.Text = $"Sent {dateSubmitted:MMM dd, yyyy} • {location}";
            lblStatus.Text = status;

            // Style the status badge based on current claim state
            switch (status.Trim().ToLower())
            {
                case "approved":
                    lblStatus.BackColor = Color.FromArgb(230, 244, 234);
                    lblStatus.ForeColor = Color.FromArgb(24, 128, 56);
                    break;
                case "rejected":
                    lblStatus.BackColor = Color.FromArgb(252, 232, 230);
                    lblStatus.ForeColor = Color.FromArgb(197, 34, 31);
                    break;
                default: // Pending
                    lblStatus.BackColor = Color.FromArgb(254, 247, 224);
                    lblStatus.ForeColor = Color.FromArgb(176, 96, 0);
                    break;
            }
            lblItemName.Location = new Point(5, 6);
            lblDetails.Location = new Point(5, 30);
            lblStatus.Location = new Point(this.Width - lblStatus.Width - 5, 8);
        }
    }
}
