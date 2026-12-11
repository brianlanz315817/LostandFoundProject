namespace LostandFoundProject
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.label19 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnVerifications = new System.Windows.Forms.Button();
            this.btnFoundItem = new System.Windows.Forms.Button();
            this.btnLostItem = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.pnlSidebar.Controls.Add(this.btnSettings);
            this.pnlSidebar.Controls.Add(this.panel7);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.label19);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnVerifications);
            this.pnlSidebar.Controls.Add(this.btnFoundItem);
            this.pnlSidebar.Controls.Add(this.btnLostItem);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.pictureBox1);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 721);
            this.pnlSidebar.TabIndex = 26;
            // 
            // panel7
            // 
            this.panel7.ForeColor = System.Drawing.Color.Coral;
            this.panel7.Location = new System.Drawing.Point(222, 0);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1042, 83);
            this.panel7.TabIndex = 23;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.Location = new System.Drawing.Point(12, 160);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(182, 50);
            this.label19.TabIndex = 10;
            this.label19.Text = "LOST AND FOUND \r\nADMIN\r\n";
            this.label19.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 671);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(220, 50);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // btnVerifications
            // 
            this.btnVerifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnVerifications.FlatAppearance.BorderSize = 0;
            this.btnVerifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerifications.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerifications.ForeColor = System.Drawing.Color.White;
            this.btnVerifications.Image = global::LostandFoundProject.Properties.Resources.search;
            this.btnVerifications.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVerifications.Location = new System.Drawing.Point(0, 424);
            this.btnVerifications.Name = "btnVerifications";
            this.btnVerifications.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnVerifications.Size = new System.Drawing.Size(220, 45);
            this.btnVerifications.TabIndex = 4;
            this.btnVerifications.Text = "   Verifications";
            this.btnVerifications.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVerifications.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVerifications.UseVisualStyleBackColor = false;
            this.btnVerifications.Click += new System.EventHandler(this.btnVerifications_Click_1);
            // 
            // btnFoundItem
            // 
            this.btnFoundItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnFoundItem.FlatAppearance.BorderSize = 0;
            this.btnFoundItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFoundItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFoundItem.ForeColor = System.Drawing.Color.White;
            this.btnFoundItem.Image = global::LostandFoundProject.Properties.Resources.folder;
            this.btnFoundItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFoundItem.Location = new System.Drawing.Point(0, 364);
            this.btnFoundItem.Name = "btnFoundItem";
            this.btnFoundItem.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnFoundItem.Size = new System.Drawing.Size(220, 45);
            this.btnFoundItem.TabIndex = 3;
            this.btnFoundItem.Text = "     Found Items";
            this.btnFoundItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFoundItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFoundItem.UseVisualStyleBackColor = false;
            this.btnFoundItem.Click += new System.EventHandler(this.btnFoundItem_Click_1);
            // 
            // btnLostItem
            // 
            this.btnLostItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnLostItem.FlatAppearance.BorderSize = 0;
            this.btnLostItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLostItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLostItem.ForeColor = System.Drawing.Color.White;
            this.btnLostItem.Image = global::LostandFoundProject.Properties.Resources.lost_and_found;
            this.btnLostItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLostItem.Location = new System.Drawing.Point(0, 304);
            this.btnLostItem.Name = "btnLostItem";
            this.btnLostItem.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnLostItem.Size = new System.Drawing.Size(220, 45);
            this.btnLostItem.TabIndex = 2;
            this.btnLostItem.Text = "     Lost Items";
            this.btnLostItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLostItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLostItem.UseVisualStyleBackColor = false;
            this.btnLostItem.Click += new System.EventHandler(this.btnLostItem_Click_1);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Image = global::LostandFoundProject.Properties.Resources.dashboard__1_;
            this.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Location = new System.Drawing.Point(0, 244);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(220, 45);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "     Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LostandFoundProject.Properties.Resources.purchase__1_;
            this.pictureBox1.Location = new System.Drawing.Point(39, 19);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(128, 128);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(220, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(1044, 721);
            this.pnlMainContent.TabIndex = 27;
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Image = global::LostandFoundProject.Properties.Resources.settings;
            this.btnSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.Location = new System.Drawing.Point(0, 544);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnSettings.Size = new System.Drawing.Size(220, 45);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "     Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Image = global::LostandFoundProject.Properties.Resources.finish;
            this.btnReports.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.Location = new System.Drawing.Point(0, 484);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 45);
            this.btnReports.TabIndex = 26;
            this.btnReports.Text = "    Abuse Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1264, 721);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "Form1";
            this.Text = "MainDashboard";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnVerifications;
        private System.Windows.Forms.Button btnFoundItem;
        private System.Windows.Forms.Button btnLostItem;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnReports;
    }
}

