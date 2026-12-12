namespace LostandFoundProject.USER_DASHBOARD
{
    partial class mainUserDashboard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.pnlPostedItems = new System.Windows.Forms.Panel();
            this.flpPostedItems = new System.Windows.Forms.FlowLayoutPanel();
            this.cmbCat = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlMyClaims = new System.Windows.Forms.Panel();
            this.flpMyClaims = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFind = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.llblView = new System.Windows.Forms.LinkLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.picBellIcon = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.txtSearch = new LostandFoundProject.PlaceHolderText();
            this.pnlPostedItems.SuspendLayout();
            this.pnlMyClaims.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBellIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.label1.Location = new System.Drawing.Point(113, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 37);
            this.label1.TabIndex = 31;
            this.label1.Text = "User Dashboard";
            // 
            // pnlPostedItems
            // 
            this.pnlPostedItems.BackColor = System.Drawing.Color.White;
            this.pnlPostedItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPostedItems.Controls.Add(this.flpPostedItems);
            this.pnlPostedItems.Controls.Add(this.cmbCat);
            this.pnlPostedItems.Controls.Add(this.txtSearch);
            this.pnlPostedItems.Controls.Add(this.label3);
            this.pnlPostedItems.Controls.Add(this.label2);
            this.pnlPostedItems.Location = new System.Drawing.Point(42, 119);
            this.pnlPostedItems.Name = "pnlPostedItems";
            this.pnlPostedItems.Size = new System.Drawing.Size(630, 520);
            this.pnlPostedItems.TabIndex = 35;
            // 
            // flpPostedItems
            // 
            this.flpPostedItems.AutoScroll = true;
            this.flpPostedItems.Location = new System.Drawing.Point(10, 76);
            this.flpPostedItems.Name = "flpPostedItems";
            this.flpPostedItems.Size = new System.Drawing.Size(605, 415);
            this.flpPostedItems.TabIndex = 4;
            // 
            // cmbCat
            // 
            this.cmbCat.ForeColor = System.Drawing.Color.Gray;
            this.cmbCat.FormattingEnabled = true;
            this.cmbCat.Location = new System.Drawing.Point(492, 18);
            this.cmbCat.Name = "cmbCat";
            this.cmbCat.Size = new System.Drawing.Size(120, 21);
            this.cmbCat.TabIndex = 3;
            this.cmbCat.SelectedIndexChanged += new System.EventHandler(this.cmbCat_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(22, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(369, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Found something that\'s yours? Tap Claim and send proof of ownership.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(21, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 21);
            this.label2.TabIndex = 0;
            this.label2.Text = "Posted Items";
            // 
            // pnlMyClaims
            // 
            this.pnlMyClaims.BackColor = System.Drawing.Color.White;
            this.pnlMyClaims.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMyClaims.Controls.Add(this.flpMyClaims);
            this.pnlMyClaims.Controls.Add(this.btnFind);
            this.pnlMyClaims.Controls.Add(this.label8);
            this.pnlMyClaims.Controls.Add(this.llblView);
            this.pnlMyClaims.Controls.Add(this.label4);
            this.pnlMyClaims.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMyClaims.ForeColor = System.Drawing.Color.Black;
            this.pnlMyClaims.Location = new System.Drawing.Point(694, 119);
            this.pnlMyClaims.Name = "pnlMyClaims";
            this.pnlMyClaims.Size = new System.Drawing.Size(300, 364);
            this.pnlMyClaims.TabIndex = 36;
            // 
            // flpMyClaims
            // 
            this.flpMyClaims.AutoScroll = true;
            this.flpMyClaims.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMyClaims.Location = new System.Drawing.Point(19, 64);
            this.flpMyClaims.Name = "flpMyClaims";
            this.flpMyClaims.Size = new System.Drawing.Size(267, 180);
            this.flpMyClaims.TabIndex = 7;
            this.flpMyClaims.WrapContents = false;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(118)))), ((int)(((byte)(78)))));
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Location = new System.Drawing.Point(16, 297);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(270, 36);
            this.btnFind.TabIndex = 6;
            this.btnFind.Text = "Find Items";
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(13, 257);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(93, 17);
            this.label8.TabIndex = 5;
            this.label8.Text = "Quick Actions";
            // 
            // llblView
            // 
            this.llblView.AutoSize = true;
            this.llblView.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblView.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(118)))), ((int)(((byte)(78)))));
            this.llblView.Location = new System.Drawing.Point(200, 20);
            this.llblView.Name = "llblView";
            this.llblView.Size = new System.Drawing.Size(95, 17);
            this.llblView.TabIndex = 1;
            this.llblView.TabStop = true;
            this.llblView.Text = "View All Claims";
            this.llblView.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 21);
            this.label4.TabIndex = 0;
            this.label4.Text = "My Claims";
            // 
            // picBellIcon
            // 
            this.picBellIcon.Image = global::LostandFoundProject.Properties.Resources.icons8_bell_50;
            this.picBellIcon.Location = new System.Drawing.Point(951, 39);
            this.picBellIcon.Name = "picBellIcon";
            this.picBellIcon.Size = new System.Drawing.Size(30, 30);
            this.picBellIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBellIcon.TabIndex = 37;
            this.picBellIcon.TabStop = false;
            this.picBellIcon.Click += new System.EventHandler(this.picBellIcon_Click);
            this.picBellIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::LostandFoundProject.Properties.Resources.graph__1_;
            this.pictureBox3.Location = new System.Drawing.Point(42, 20);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(64, 64);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox3.TabIndex = 34;
            this.pictureBox3.TabStop = false;
            // 
            // txtSearch
            // 
            this.txtSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtSearch.Location = new System.Drawing.Point(354, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search items";
            this.txtSearch.Size = new System.Drawing.Size(120, 20);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged_1);
            // 
            // mainUserDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.picBellIcon);
            this.Controls.Add(this.pnlMyClaims);
            this.Controls.Add(this.pnlPostedItems);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.Gray;
            this.Name = "mainUserDashboard";
            this.Size = new System.Drawing.Size(1280, 760);
            this.pnlPostedItems.ResumeLayout(false);
            this.pnlPostedItems.PerformLayout();
            this.pnlMyClaims.ResumeLayout(false);
            this.pnlMyClaims.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBellIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Panel pnlPostedItems;
        private LostandFoundProject.PlaceHolderText txtSearch;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbCat;
        private System.Windows.Forms.FlowLayoutPanel flpPostedItems;
        private System.Windows.Forms.Panel pnlMyClaims;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.LinkLabel llblView;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.FlowLayoutPanel flpMyClaims;
        private System.Windows.Forms.PictureBox picBellIcon;
    }
}
