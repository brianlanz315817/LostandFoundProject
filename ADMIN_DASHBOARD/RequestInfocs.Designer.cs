namespace LostandFoundProject.ADMIN_DASHBOARD
{
    partial class RequestInfocs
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
            this.pnlAdminClaimDetails = new System.Windows.Forms.Panel();
            this.btnAdminSend = new System.Windows.Forms.Button();
            this.txtAdminReply = new System.Windows.Forms.TextBox();
            this.flpAdminMessages = new System.Windows.Forms.FlowLayoutPanel();
            this.lblAdminSelectedHeader = new System.Windows.Forms.Label();
            this.pnlAdminPendingClaims = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flpPendingClaimList = new System.Windows.Forms.FlowLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlAdminClaimDetails.SuspendLayout();
            this.pnlAdminPendingClaims.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAdminClaimDetails
            // 
            this.pnlAdminClaimDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAdminClaimDetails.Controls.Add(this.btnAdminSend);
            this.pnlAdminClaimDetails.Controls.Add(this.txtAdminReply);
            this.pnlAdminClaimDetails.Controls.Add(this.flpAdminMessages);
            this.pnlAdminClaimDetails.Controls.Add(this.lblAdminSelectedHeader);
            this.pnlAdminClaimDetails.Location = new System.Drawing.Point(295, 95);
            this.pnlAdminClaimDetails.Name = "pnlAdminClaimDetails";
            this.pnlAdminClaimDetails.Size = new System.Drawing.Size(540, 500);
            this.pnlAdminClaimDetails.TabIndex = 39;
            // 
            // btnAdminSend
            // 
            this.btnAdminSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdminSend.AutoSize = true;
            this.btnAdminSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(118)))), ((int)(((byte)(78)))));
            this.btnAdminSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminSend.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminSend.ForeColor = System.Drawing.Color.White;
            this.btnAdminSend.Location = new System.Drawing.Point(435, 462);
            this.btnAdminSend.Name = "btnAdminSend";
            this.btnAdminSend.Size = new System.Drawing.Size(75, 29);
            this.btnAdminSend.TabIndex = 37;
            this.btnAdminSend.Text = "Send";
            this.btnAdminSend.UseVisualStyleBackColor = false;
            this.btnAdminSend.Click += new System.EventHandler(this.btnAdminSend_Click);
            // 
            // txtAdminReply
            // 
            this.txtAdminReply.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAdminReply.BackColor = System.Drawing.Color.White;
            this.txtAdminReply.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdminReply.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdminReply.Location = new System.Drawing.Point(24, 464);
            this.txtAdminReply.Name = "txtAdminReply";
            this.txtAdminReply.Size = new System.Drawing.Size(391, 27);
            this.txtAdminReply.TabIndex = 36;
            // 
            // flpAdminMessages
            // 
            this.flpAdminMessages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpAdminMessages.AutoScroll = true;
            this.flpAdminMessages.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpAdminMessages.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpAdminMessages.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpAdminMessages.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flpAdminMessages.Location = new System.Drawing.Point(22, 48);
            this.flpAdminMessages.Name = "flpAdminMessages";
            this.flpAdminMessages.Size = new System.Drawing.Size(488, 405);
            this.flpAdminMessages.TabIndex = 1;
            this.flpAdminMessages.WrapContents = false;
            // 
            // lblAdminSelectedHeader
            // 
            this.lblAdminSelectedHeader.AutoSize = true;
            this.lblAdminSelectedHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminSelectedHeader.Location = new System.Drawing.Point(18, 12);
            this.lblAdminSelectedHeader.Name = "lblAdminSelectedHeader";
            this.lblAdminSelectedHeader.Size = new System.Drawing.Size(290, 23);
            this.lblAdminSelectedHeader.TabIndex = 0;
            this.lblAdminSelectedHeader.Text = "Select a claim to view conversation";
            // 
            // pnlAdminPendingClaims
            // 
            this.pnlAdminPendingClaims.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlAdminPendingClaims.Controls.Add(this.panel1);
            this.pnlAdminPendingClaims.Controls.Add(this.label3);
            this.pnlAdminPendingClaims.Location = new System.Drawing.Point(25, 95);
            this.pnlAdminPendingClaims.Name = "pnlAdminPendingClaims";
            this.pnlAdminPendingClaims.Size = new System.Drawing.Size(255, 500);
            this.pnlAdminPendingClaims.TabIndex = 38;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.flpPendingClaimList);
            this.panel1.Location = new System.Drawing.Point(12, 48);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(230, 440);
            this.panel1.TabIndex = 1;
            // 
            // flpPendingClaimList
            // 
            this.flpPendingClaimList.AutoScroll = true;
            this.flpPendingClaimList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPendingClaimList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpPendingClaimList.Location = new System.Drawing.Point(0, 0);
            this.flpPendingClaimList.Name = "flpPendingClaimList";
            this.flpPendingClaimList.Size = new System.Drawing.Size(230, 440);
            this.flpPendingClaimList.TabIndex = 1;
            this.flpPendingClaimList.WrapContents = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Pending Claims";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(22, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(410, 15);
            this.label1.TabIndex = 37;
            this.label1.Text = "Follow up with claimants to verify item ownership and review responses.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.label2.Location = new System.Drawing.Point(18, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(356, 37);
            this.label2.TabIndex = 36;
            this.label2.Text = "Request more information";
            // 
            // btnBack
            // 
            this.btnBack.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBack.Image = global::LostandFoundProject.Properties.Resources.icons8_back_48_1_;
            this.btnBack.Location = new System.Drawing.Point(781, 23);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(42, 35);
            this.btnBack.TabIndex = 40;
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // RequestInfocs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.pnlAdminClaimDetails);
            this.Controls.Add(this.pnlAdminPendingClaims);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Name = "RequestInfocs";
            this.Size = new System.Drawing.Size(1280, 760);

            this.pnlAdminClaimDetails.ResumeLayout(false);
            this.pnlAdminClaimDetails.PerformLayout();
            this.pnlAdminPendingClaims.ResumeLayout(false);
            this.pnlAdminPendingClaims.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlAdminClaimDetails;
        private System.Windows.Forms.Button btnAdminSend;
        private System.Windows.Forms.TextBox txtAdminReply;
        private System.Windows.Forms.FlowLayoutPanel flpAdminMessages;
        private System.Windows.Forms.Label lblAdminSelectedHeader;
        private System.Windows.Forms.Panel pnlAdminPendingClaims;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flpPendingClaimList;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnBack;
    }
}
