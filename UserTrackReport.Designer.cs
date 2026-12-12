namespace LostandFoundProject
{
    partial class UserTrackReport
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlAlertBanner = new System.Windows.Forms.Panel();
            this.lblClaimSubtitle = new System.Windows.Forms.Label();
            this.lblAlertTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlAdminNotice = new System.Windows.Forms.Panel();
            this.btnAppealDecision = new System.Windows.Forms.Button();
            this.pnlWarn3 = new System.Windows.Forms.Panel();
            this.pnlWarn2 = new System.Windows.Forms.Panel();
            this.pnlWarn1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnUnderstand = new System.Windows.Forms.Button();
            this.lblReasonText = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.picEvidence = new System.Windows.Forms.PictureBox();
            this.pnlAlertBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlAdminNotice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEvidence)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.lblTitle.Location = new System.Drawing.Point(23, 23);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 37);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Notice from admin";
            // 
            // pnlAlertBanner
            // 
            this.pnlAlertBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.pnlAlertBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAlertBanner.Controls.Add(this.lblClaimSubtitle);
            this.pnlAlertBanner.Controls.Add(this.lblAlertTitle);
            this.pnlAlertBanner.Controls.Add(this.pictureBox1);
            this.pnlAlertBanner.Location = new System.Drawing.Point(19, 103);
            this.pnlAlertBanner.Name = "pnlAlertBanner";
            this.pnlAlertBanner.Size = new System.Drawing.Size(994, 75);
            this.pnlAlertBanner.TabIndex = 3;
            this.pnlAlertBanner.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAlertBanner_Paint);
            // 
            // lblClaimSubtitle
            // 
            this.lblClaimSubtitle.AutoSize = true;
            this.lblClaimSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClaimSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(60)))), ((int)(((byte)(55)))));
            this.lblClaimSubtitle.Location = new System.Drawing.Point(111, 47);
            this.lblClaimSubtitle.Name = "lblClaimSubtitle";
            this.lblClaimSubtitle.Size = new System.Drawing.Size(78, 13);
            this.lblClaimSubtitle.TabIndex = 2;
            this.lblClaimSubtitle.Text = "Claimed Items";
            // 
            // lblAlertTitle
            // 
            this.lblAlertTitle.AutoSize = true;
            this.lblAlertTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlertTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(43)))), ((int)(((byte)(33)))));
            this.lblAlertTitle.Location = new System.Drawing.Point(111, 21);
            this.lblAlertTitle.Name = "lblAlertTitle";
            this.lblAlertTitle.Size = new System.Drawing.Size(149, 17);
            this.lblAlertTitle.TabIndex = 1;
            this.lblAlertTitle.Text = "No notice from admin!";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LostandFoundProject.Properties.Resources.icons8_warning_80;
            this.pictureBox1.Location = new System.Drawing.Point(16, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(62, 67);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pnlAdminNotice
            // 
            this.pnlAdminNotice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdminNotice.Controls.Add(this.picEvidence);
            this.pnlAdminNotice.Controls.Add(this.btnAppealDecision);
            this.pnlAdminNotice.Controls.Add(this.pnlWarn3);
            this.pnlAdminNotice.Controls.Add(this.pnlWarn2);
            this.pnlAdminNotice.Controls.Add(this.pnlWarn1);
            this.pnlAdminNotice.Controls.Add(this.label4);
            this.pnlAdminNotice.Controls.Add(this.btnUnderstand);
            this.pnlAdminNotice.Controls.Add(this.lblReasonText);
            this.pnlAdminNotice.Controls.Add(this.label3);
            this.pnlAdminNotice.Location = new System.Drawing.Point(19, 194);
            this.pnlAdminNotice.Name = "pnlAdminNotice";
            this.pnlAdminNotice.Size = new System.Drawing.Size(994, 400);
            this.pnlAdminNotice.TabIndex = 4;
            this.pnlAdminNotice.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAdminNotice_Paint);
            // 
            // btnAppealDecision
            // 
            this.btnAppealDecision.BackColor = System.Drawing.Color.White;
            this.btnAppealDecision.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppealDecision.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAppealDecision.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnAppealDecision.Location = new System.Drawing.Point(139, 345);
            this.btnAppealDecision.Name = "btnAppealDecision";
            this.btnAppealDecision.Size = new System.Drawing.Size(153, 36);
            this.btnAppealDecision.TabIndex = 7;
            this.btnAppealDecision.Text = "Appeal decision";
            this.btnAppealDecision.UseVisualStyleBackColor = false;
            this.btnAppealDecision.Click += new System.EventHandler(this.btnAppealDecision_Click);
            // 
            // pnlWarn3
            // 
            this.pnlWarn3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(228)))), ((int)(((byte)(226)))));
            this.pnlWarn3.Location = new System.Drawing.Point(262, 121);
            this.pnlWarn3.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlWarn3.Name = "pnlWarn3";
            this.pnlWarn3.Size = new System.Drawing.Size(115, 8);
            this.pnlWarn3.TabIndex = 6;
            // 
            // pnlWarn2
            // 
            this.pnlWarn2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(228)))), ((int)(((byte)(226)))));
            this.pnlWarn2.Location = new System.Drawing.Point(139, 121);
            this.pnlWarn2.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlWarn2.Name = "pnlWarn2";
            this.pnlWarn2.Size = new System.Drawing.Size(115, 8);
            this.pnlWarn2.TabIndex = 5;
            // 
            // pnlWarn1
            // 
            this.pnlWarn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(228)))), ((int)(((byte)(226)))));
            this.pnlWarn1.Location = new System.Drawing.Point(16, 121);
            this.pnlWarn1.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlWarn1.Name = "pnlWarn1";
            this.pnlWarn1.Size = new System.Drawing.Size(115, 8);
            this.pnlWarn1.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(13, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "WARNING LEVEL";
            // 
            // btnUnderstand
            // 
            this.btnUnderstand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(59)))), ((int)(((byte)(46)))));
            this.btnUnderstand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnderstand.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnderstand.ForeColor = System.Drawing.Color.White;
            this.btnUnderstand.Location = new System.Drawing.Point(16, 345);
            this.btnUnderstand.Name = "btnUnderstand";
            this.btnUnderstand.Size = new System.Drawing.Size(115, 36);
            this.btnUnderstand.TabIndex = 2;
            this.btnUnderstand.Text = "I understand";
            this.btnUnderstand.UseVisualStyleBackColor = false;
            this.btnUnderstand.Click += new System.EventHandler(this.btnUnderstand_Click);
            // 
            // lblReasonText
            // 
            this.lblReasonText.AutoSize = true;
            this.lblReasonText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReasonText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.lblReasonText.Location = new System.Drawing.Point(11, 53);
            this.lblReasonText.Name = "lblReasonText";
            this.lblReasonText.Size = new System.Drawing.Size(168, 21);
            this.lblReasonText.TabIndex = 1;
            this.lblReasonText.Text = "No notice from admin!";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(12, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(149, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "REASON FROM ADMIN";
            // 
            // picEvidence
            // 
            this.picEvidence.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picEvidence.Location = new System.Drawing.Point(641, 20);
            this.picEvidence.Name = "picEvidence";
            this.picEvidence.Size = new System.Drawing.Size(182, 178);
            this.picEvidence.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEvidence.TabIndex = 8;
            this.picEvidence.TabStop = false;
            this.picEvidence.Click += new System.EventHandler(this.picEvidence_Click);
            // 
            // UserTrackReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlAdminNotice);
            this.Controls.Add(this.pnlAlertBanner);
            this.Controls.Add(this.lblTitle);
            this.Name = "UserTrackReport";
            this.Size = new System.Drawing.Size(1044, 721);
            this.pnlAlertBanner.ResumeLayout(false);
            this.pnlAlertBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlAdminNotice.ResumeLayout(false);
            this.pnlAdminNotice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEvidence)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlAlertBanner;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAlertTitle;
        private System.Windows.Forms.Label lblClaimSubtitle;
        private System.Windows.Forms.Panel pnlAdminNotice;
        private System.Windows.Forms.Label lblReasonText;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnUnderstand;
        private System.Windows.Forms.Button btnAppealDecision;
        private System.Windows.Forms.Panel pnlWarn3;
        private System.Windows.Forms.Panel pnlWarn2;
        private System.Windows.Forms.Panel pnlWarn1;
        private System.Windows.Forms.PictureBox picEvidence;
    }
}
