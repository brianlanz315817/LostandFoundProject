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


namespace LostandFoundProject
{
    public partial class LostItems : UserControl
    {
        string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";

        private int itemCounter = 1;
        private string uploadedImagePath = string.Empty;

        public LostItems()
        {
            
            InitializeComponent();
            cmbCategory.Items.AddRange(new object[]
            { 
                "Electronics & Gadgets", "Wallets & Bags", "IDs & Cards", "Keys & Keychains", "Clothing & Footwear", "Jewelry & Accessories",
            "Books & School Supplies", "Documents & Papers", "Personal Items", "Sports & Musical Gea", "Others"
            });

            cmbLocation.Items.AddRange(new object[]
            {
                "Amaya I", "Amaya II", "Amaya III", "Amaya IV", "Amaya V", "Amaya VI", "Amaya VII", "Bagtas", "Barangay I (Poblacion)", "Barangay II (Poblacion)",
                "Barangay III (Poblacion)", "Barangay IV (Poblacion)", "Biga", "Biwas", "Bucal", "Bunga", "Calibuyo", "Capipisa", "Daang Amaya I", "Daang Amaya II",
                "Daang Amaya III", "Halayhay", "Julugan I", "Julugan II", "Julugan III", "Julugan IV", "Julugan V", "Julugan VI", "Julugan VII", "Julugan VIII",
                "Lambingan", "Mulawin", "Paradahan I", "Paradahan II", "Punta I", "Punta II", "Sahud Ulan", "Sanja Mayor", "Santol", "Tanauan", "Tres Cruses"
            });
            LoadLostItems();
        }
        private void LostItems_Load(object sender, EventArgs e)
        {
            LoadLostItems();
        }
        private void LoadLostItems()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT ItemCode, ItemName, FORMAT(DateReported, 'MMM dd, yyyy') AS DateReported, LocationFound, Status FROM LostItems ORDER BY ItemID DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Clear manual rows and populate your 5 columns
                    dtgLostItem.Rows.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        dtgLostItem.Rows.Add(
                            row["ItemCode"].ToString(),
                            row["ItemName"].ToString(),
                            row["DateReported"].ToString(),
                            row["LocationFound"].ToString(),
                            row["Status"].ToString()
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegisterItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text) || txtItem.Text == "Enter item")
            {
                MessageBox.Show("Please enter the item name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItem.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbLocation.Text) || cmbLocation.Text == "Select or enter location")
            {
                MessageBox.Show("Please select or enter a location.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbLocation.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"INSERT INTO LostItems (ItemName, Category, Description, LocationFound, DateReported, PhotoPath, Status) 
                                     VALUES (@ItemName, @Category, @Description, @LocationFound, @DateReported, @PhotoPath, 'Lost')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemName", txtItem.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                        cmd.Parameters.AddWithValue("@Description", txtDescript.Text.Trim());
                        cmd.Parameters.AddWithValue("@LocationFound", cmbLocation.Text.Trim());
                        cmd.Parameters.AddWithValue("@DateReported", dtpDate.Value.Date);
                        cmd.Parameters.AddWithValue("@PhotoPath", string.IsNullOrEmpty(uploadedImagePath) ? (object)DBNull.Value : uploadedImagePath);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        ClearForm();
                        LoadLostItems();
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        
       

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadLostItems();
            picUploadbox.Image = null;
            uploadedImagePath = string.Empty;
            picIcon.Visible = true;
            label10.Visible = true;
        }
        private void ClearForm()
        {
            txtItem.Clear();
            cmbCategory.SelectedIndex = -1;
            txtDescript.Clear();
            cmbLocation.SelectedIndex = -1;
            cmbLocation.Text = string.Empty;
            dtpDate.Value = DateTime.Now;
            uploadedImagePath = string.Empty;

            
        }

        private void picUploadbox_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Item Photo";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    uploadedImagePath = ofd.FileName;

                    picUploadbox.Image = Image.FromFile(uploadedImagePath);
                    picUploadbox.SizeMode = PictureBoxSizeMode.Zoom;

                    picIcon.Visible = false;
                    label10.Visible = false;

                }
            }
        }

        
    }
}
