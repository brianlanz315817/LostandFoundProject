using LostandFoundProject.USER_DASHBOARD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LostandFoundProject
{
    public partial class AiAssisstant : UserControl
    {
        private string connString = @"Data Source=DESKTOP-R6BHOJE\SQLEXPRESS;Initial Catalog=LostandFoundDB_Clone;Integrated Security=True;TrustServerCertificate=True;";
        private string uploadedReferencePath = string.Empty;
        private int selectedOptionIndex = 0;

        // Stores the ItemCodes for the 4 closest found items and the currently chosen match
        private string[] matchedItemCodes = new string[4];
        private string selectedMatchItemCode = string.Empty;
        public AiAssisstant()
        {
            InitializeComponent();

            cmbCategory.Items.AddRange(new object[]
            {
                "Electronics & Gadgets", "Wallets & Bags", "IDs & Cards", "Keys & Keychains", "Clothing & Footwear", "Jewelry & Accessories",
            "Books & School Supplies", "Documents & Papers", "Personal Items", "Sports & Musical Gea", "Others"
            });


            picOption1.Cursor = Cursors.Hand;
            picOption2.Cursor = Cursors.Hand;
            picOption3.Cursor = Cursors.Hand;
            picOption4.Cursor = Cursors.Hand;

            picOption1.Click += (s, e) => { SelectSketchOption(1, picOption1); SelectMatchCard(0); };
            picOption2.Click += (s, e) => { SelectSketchOption(2, picOption2); SelectMatchCard(1); };
            picOption3.Click += (s, e) => { SelectSketchOption(3, picOption3); SelectMatchCard(2); };
            picOption4.Click += (s, e) => { SelectSketchOption(4, picOption4); SelectMatchCard(3); };
        }
            private void WireMatchCardClick(Panel card, int index)
            {
            card.Cursor = Cursors.Hand;
            card.Click += (s, e) => OpenClaimingItemPage(index);

            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += (s, e) => OpenClaimingItemPage(index);
            }
        }
        private void OpenClaimingItemPage(int index)
        {
            if (index < 0 || index >= 4 || string.IsNullOrEmpty(matchedItemCodes[index])) return;

            SelectMatchCard(index);
            NavigateToClaimingItem(selectedMatchItemCode);
        }

        private void OpenMyClaimsFromMatch(int index)
        {
            if (index < 0 || index >= 4 || string.IsNullOrEmpty(matchedItemCodes[index])) return;

            SelectMatchCard(index);

            // Navigate directly to the My Claims UserControl inside User_dashboard's main panel
            myClaims claimsPage = new myClaims();
            claimsPage.Dock = DockStyle.Fill;

            Control parentPanel = this.Parent;
            if (parentPanel != null)
            {
                parentPanel.Controls.Clear();
                parentPanel.Controls.Add(claimsPage);
            }
        }
        private void pnlUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Reference Photo";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    uploadedReferencePath = ofd.FileName;
                    pnlUpload.BackgroundImage = Image.FromFile(uploadedReferencePath);
                    pnlUpload.BackgroundImageLayout = ImageLayout.Zoom;

                    foreach (Control c in pnlUpload.Controls)
                        c.Visible = false;
                }
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please describe what you lost first.", "Description Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> keywords = ExtractKeywords(txtDescription.Text);
            string categoryText = cmbCategory.SelectedIndex != -1 ? cmbCategory.Text : "General Item";

            // Scan all posted items on the dashboard, load their real photos into the 4 boxes, and rank by match %
            SearchClosestFoundItems(keywords, categoryText);
        }

        private List<string> ExtractKeywords(string text)
        {
            string[] stopWords = { "i", "lost", "my", "a", "an", "the", "with", "and", "in", "on", "at", "near", "it", "is", "was", "has", "for", "of" };
            return text.Split(new[] { ' ', ',', '.', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(w => w.Trim())
                       .Where(w => w.Length > 2 && !stopWords.Contains(w.ToLower()))
                       .Distinct(StringComparer.OrdinalIgnoreCase)
                       .Take(6)
                       .ToList();
        }

        private Bitmap RenderSketchCard(int width, int height, string header, string summary, int variant)
        {
            Bitmap bmp = new Bitmap(Math.Max(width, 200), Math.Max(height, 140));
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(248, 250, 249));

                using (Pen dashedPen = new Pen(Color.FromArgb(46, 139, 87), 2) { DashStyle = DashStyle.Dash })
                {
                    int shift = variant * 3;
                    g.DrawRectangle(dashedPen, 16 + shift, 14, bmp.Width - 36 - shift, bmp.Height - 54);
                }

                if (!string.IsNullOrEmpty(uploadedReferencePath) && File.Exists(uploadedReferencePath))
                {
                    using (Image refImg = Image.FromFile(uploadedReferencePath))
                    {
                        g.DrawImage(refImg, new Rectangle(bmp.Width / 2 - 35, 20, 70, 50));
                    }
                }

                using (Font titleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (Font bodyFont = new Font("Segoe UI", 8f, FontStyle.Regular))
                using (Brush greenBrush = new SolidBrush(Color.FromArgb(31, 117, 83)))
                using (Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                {
                    g.DrawString(header, titleFont, greenBrush, 12, bmp.Height - 40);
                    g.DrawString(summary, bodyFont, textBrush, new RectangleF(12, bmp.Height - 22, bmp.Width - 24, 20));
                }
            }
            return bmp;
        }

        private void SelectSketchOption(int index, PictureBox selectedBox)
        {
            selectedOptionIndex = index;
            picOption1.BackColor = Color.White;
            picOption2.BackColor = Color.White;
            picOption3.BackColor = Color.White;
            picOption4.BackColor = Color.White;

            selectedBox.BackColor = Color.FromArgb(232, 245, 238);
        }

        // 3. Query LostItems and populate the 4 match panels
        private void SearchClosestFoundItems(List<string> keywords, string selectedCategory)
        {
            var scoredItems = new List<(string Code, string Name, int Score, string PhotoPath)>();
            bool hasUploadedPhoto = !string.IsNullOrEmpty(uploadedReferencePath) && File.Exists(uploadedReferencePath);

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT * FROM LostItems 
                             WHERE Status NOT IN ('Approved', 'Claimed', 'Rejected')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            string photoCol = null;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                string colName = reader.GetName(i);
                                if (colName.Equals("PhotoPath", StringComparison.OrdinalIgnoreCase) ||
                                    colName.Equals("ImagePath", StringComparison.OrdinalIgnoreCase) ||
                                    colName.Equals("ItemPhoto", StringComparison.OrdinalIgnoreCase))
                                {
                                    photoCol = colName;
                                    break;
                                }
                            }

                            while (reader.Read())
                            {
                                string code = reader["ItemCode"].ToString();
                                string name = reader["ItemName"].ToString();
                                string cat = reader["Category"] == DBNull.Value ? "" : reader["Category"].ToString();
                                string desc = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString();
                                string loc = reader["LocationFound"] == DBNull.Value ? "" : reader["LocationFound"].ToString();
                                string photoPath = (photoCol != null && reader[photoCol] != DBNull.Value)
                                    ? reader[photoCol].ToString()
                                    : string.Empty;

                                // 1. Calculate Text + Category Score (0 to 100)
                                double textScore = 0;
                                if (keywords.Count > 0)
                                {
                                    string nameLower = name.ToLower();
                                    string detailsLower = $"{desc} {loc}".ToLower();

                                    int nameHits = keywords.Count(k => nameLower.Contains(k.ToLower()));
                                    textScore += ((double)nameHits / keywords.Count) * 50.0;

                                    int detailHits = keywords.Count(k => detailsLower.Contains(k.ToLower()));
                                    textScore += ((double)detailHits / keywords.Count) * 35.0;
                                }

                                if (cmbCategory.SelectedIndex != -1 &&
                                    cat.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase))
                                {
                                    textScore += 15.0;
                                }

                                // 2. Calculate Visual Image Similarity if user uploaded a reference photo
                                double finalScore = textScore;
                                if (hasUploadedPhoto && !string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
                                {
                                    double imageSimilarity = CalculateImageSimilarity(uploadedReferencePath, photoPath);
                                    // Blend 60% Text/Category + 40% Visual Photo Similarity
                                    finalScore = (textScore * 0.60) + (imageSimilarity * 0.40);
                                }

                                int finalPercentage = Math.Min(99, (int)Math.Round(finalScore));

                                if (finalPercentage >= 10)
                                {
                                    // Clean display name so it doesn't overlap the percentage label
                                    scoredItems.Add((code, name, finalPercentage, photoPath));
                                }
                            }
                        }
                    }
                }

                var top4 = scoredItems.OrderByDescending(x => x.Score).Take(4).ToList();
                DisplayTop4Matches(top4);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error matching posted items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private double CalculateImageSimilarity(string imagePath1, string imagePath2)
        {
            try
            {
                using (Image img1 = Image.FromFile(imagePath1))
                using (Image img2 = Image.FromFile(imagePath2))
                using (Bitmap bmp1 = new Bitmap(img1, new Size(8, 8)))
                using (Bitmap bmp2 = new Bitmap(img2, new Size(8, 8)))
                {
                    double totalDiff = 0;
                    double maxPossibleDiff = 64 * 3 * 255.0; // 64 pixels * 3 channels (R,G,B) * 255

                    for (int x = 0; x < 8; x++)
                    {
                        for (int y = 0; y < 8; y++)
                        {
                            Color c1 = bmp1.GetPixel(x, y);
                            Color c2 = bmp2.GetPixel(x, y);

                            totalDiff += Math.Abs(c1.R - c2.R);
                            totalDiff += Math.Abs(c1.G - c2.G);
                            totalDiff += Math.Abs(c1.B - c2.B);
                        }
                    }

                    double similarity = (1.0 - (totalDiff / maxPossibleDiff)) * 100.0;
                    return Math.Max(0, similarity);
                }
            }
            catch
            {
                return 0;
            }
        }
        private void DisplayTop4Matches(List<(string Code, string Name, int Score)> matches)
            {
            Panel[] cards = { pnlMatch1, pnlMatch2, pnlMatch3, pnlMatch4 };
            Label[] nameLabels = { lblMatch1Name, lblMatch2Name, lblMatch3Name, lblMatch4Name };
            Label[] pctLabels = { lblMatch1Pct, lblMatch2Pct, lblMatch3Pct, lblMatch4Pct };

            selectedMatchItemCode = string.Empty;

            for (int i = 0; i < 4; i++)
            {
                cards[i].BackColor = Color.White;
                if (i < matches.Count)
                {
                    matchedItemCodes[i] = matches[i].Code;
                    nameLabels[i].Text = matches[i].Name;
                    pctLabels[i].Text = $"{matches[i].Score}%";
                    cards[i].Visible = true;
                }
                else
                {
                    matchedItemCodes[i] = string.Empty;
                    cards[i].Visible = false;
                }
            }

            if (matches.Count > 0)
            {
                SelectMatchCard(0);
            }
        }

        private void SelectMatchCard(int index)
        {
            if (index < 0 || index >= 4 || string.IsNullOrEmpty(matchedItemCodes[index])) return;

            Panel[] cards = { pnlMatch1, pnlMatch2, pnlMatch3, pnlMatch4 };
            for (int i = 0; i < 4; i++)
                cards[i].BackColor = Color.White;

            cards[index].BackColor = Color.FromArgb(232, 245, 238);
            selectedMatchItemCode = matchedItemCodes[index];
        }

        private void btnRegenerate_Click(object sender, EventArgs e)
        {
            btnGenerate_Click(sender, e);
        }

        private void btnClaimItems_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMatchItemCode))
            {
                MessageBox.Show("Please generate matches and select one of the closest found items first.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show($"Proceeding to claim item: {selectedMatchItemCode}", "Claim Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void DisplayTop4Matches(List<(string Code, string Name, int Score, string PhotoPath)> matches)
        {
            PictureBox[] photoBoxes = { picOption1, picOption2, picOption3, picOption4 };
            Panel[] cards = { pnlMatch1, pnlMatch2, pnlMatch3, pnlMatch4 };
            Label[] nameLabels = { lblMatch1Name, lblMatch2Name, lblMatch3Name, lblMatch4Name };
            Label[] pctLabels = { lblMatch1Pct, lblMatch2Pct, lblMatch3Pct, lblMatch4Pct };

            selectedMatchItemCode = string.Empty;

            for (int i = 0; i < 4; i++)
            {
                photoBoxes[i].BackColor = Color.White;
                photoBoxes[i].SizeMode = PictureBoxSizeMode.Zoom;
                cards[i].BackColor = Color.White;

                if (i < matches.Count)
                {
                    matchedItemCodes[i] = matches[i].Code;
                    nameLabels[i].Text = matches[i].Name;
                    pctLabels[i].Text = $"{matches[i].Score}%";
                    cards[i].Visible = true;

                    // Load the actual photo of the matched item from LostItems
                    if (!string.IsNullOrEmpty(matches[i].PhotoPath) && File.Exists(matches[i].PhotoPath))
                    {
                        photoBoxes[i].Image = Image.FromFile(matches[i].PhotoPath);
                    }
                    else
                    {
                        // Fallback placeholder if the posted item has no photo file on disk
                        photoBoxes[i].Image = RenderSketchCard(photoBoxes[i].Width, photoBoxes[i].Height, matches[i].Name, $"{matches[i].Score}% Match", i + 1);
                    }
                }
                else
                {
                    matchedItemCodes[i] = string.Empty;
                    photoBoxes[i].Image = null;
                    cards[i].Visible = false;
                }
            }

            if (matches.Count > 0)
            {
                SelectMatchCard(0);
                SelectSketchOption(1, picOption1);
            }
            else
            {
                MessageBox.Show("No matching items found on the dashboard for that description.", "No Matches Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMatchItemCode))
            {
                MessageBox.Show("Please click 'Show items' and select one of the matched items first.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            NavigateToClaimingItem(selectedMatchItemCode);
        }
        private void NavigateToClaimingItem(string itemCode)
        {
            USER_DASHBOARD.SubmitClaimView claimPage = new USER_DASHBOARD.SubmitClaimView(itemCode);
            claimPage.Dock = DockStyle.Fill;

            Control parentPanel = this.Parent;
            if (parentPanel != null)
            {
                parentPanel.Controls.Clear();
                parentPanel.Controls.Add(claimPage);
            }
        }
    }
}
