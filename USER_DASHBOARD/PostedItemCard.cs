using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace LostandFoundProject.USER_DASHBOARD
{
    public partial class PostedItemCard : UserControl
    {
        
        public string Category { get; private set; }
        public string LocationFound { get; private set; }
        public DateTime DateReported { get; private set; }
        public string Description { get; private set; }
        public string PhotoPath { get; private set; }
        public string ItemCode { get; private set; }
        public string ItemName { get; private set; }

        public event EventHandler ClaimClicked;
        public PostedItemCard()
        {
            InitializeComponent();
        }

        public void SetItemData(string itemCode, string itemName, string category, string location, DateTime dateReported, string description, string photoPath)    
        {
            ItemCode = itemCode;
            ItemName = itemName;
            Category = category;
            LocationFound = location;
            DateReported = dateReported;
            Description = description;
            PhotoPath = photoPath;

            // Update these control names to match your labels/PictureBox inside PostedItemCard.cs
            lblItemName.Text = itemName;
            lblCategory.Text = category;
            lblLocationDate.Text = $"{location} • {dateReported:MMM dd, yyyy}";

            if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
            {
                picItemPhoto.Image = Image.FromFile(photoPath);
                picItemPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            ClaimClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
