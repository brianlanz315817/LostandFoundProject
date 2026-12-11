namespace LostandFoundProject
{
    partial class myClaims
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlYourClaims = new System.Windows.Forms.Panel();
            this.flpClaimList = new System.Windows.Forms.FlowLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlClaimDetails = new System.Windows.Forms.Panel();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtReply = new System.Windows.Forms.TextBox();
            this.flpMessages = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSelectedHeader = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlYourClaims.SuspendLayout();
            this.pnlClaimDetails.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.label2.Location = new System.Drawing.Point(18, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 37);
            this.label2.TabIndex = 32;
            this.label2.Text = "My Claims";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(22, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(417, 15);
            this.label1.TabIndex = 33;
            this.label1.Text = "Manage lost and found items, verify claims, and keep the community safe.";
            // 
            // pnlYourClaims
            // 
            this.pnlYourClaims.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlYourClaims.Controls.Add(this.panel1);
            this.pnlYourClaims.Controls.Add(this.label3);
            this.pnlYourClaims.Location = new System.Drawing.Point(25, 95);
            this.pnlYourClaims.Name = "pnlYourClaims";
            this.pnlYourClaims.Size = new System.Drawing.Size(255, 500);
            this.pnlYourClaims.TabIndex = 34;
            // 
            // flpClaimList
            // 
            this.flpClaimList.AutoScroll = true;
            this.flpClaimList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpClaimList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpClaimList.Location = new System.Drawing.Point(0, 0);
            this.flpClaimList.Name = "flpClaimList";
            this.flpClaimList.Size = new System.Drawing.Size(230, 440);
            this.flpClaimList.TabIndex = 1;
            this.flpClaimList.WrapContents = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Your Claims";
            // 
            // pnlClaimDetails
            // 
            this.pnlClaimDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlClaimDetails.Controls.Add(this.btnSend);
            this.pnlClaimDetails.Controls.Add(this.txtReply);
            this.pnlClaimDetails.Controls.Add(this.flpMessages);
            this.pnlClaimDetails.Controls.Add(this.lblSelectedHeader);
            this.pnlClaimDetails.Location = new System.Drawing.Point(295, 95);
            this.pnlClaimDetails.Name = "pnlClaimDetails";
            this.pnlClaimDetails.Size = new System.Drawing.Size(540, 500);
            this.pnlClaimDetails.TabIndex = 35;
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.AutoSize = true;
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(118)))), ((int)(((byte)(78)))));
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(435, 462);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 29);
            this.btnSend.TabIndex = 37;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // txtReply
            // 
            this.txtReply.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReply.BackColor = System.Drawing.Color.White;
            this.txtReply.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReply.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReply.Location = new System.Drawing.Point(24, 464);
            this.txtReply.Name = "txtReply";
            this.txtReply.Size = new System.Drawing.Size(391, 27);
            this.txtReply.TabIndex = 36;
            // 
            // flpMessages
            // 
            this.flpMessages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMessages.AutoScroll = true;
            this.flpMessages.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpMessages.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpMessages.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMessages.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flpMessages.Location = new System.Drawing.Point(22, 48);
            this.flpMessages.Name = "flpMessages";
            this.flpMessages.Size = new System.Drawing.Size(488, 405);
            this.flpMessages.TabIndex = 1;
            this.flpMessages.WrapContents = false;
            // 
            // lblSelectedHeader
            // 
            this.lblSelectedHeader.AutoSize = true;
            this.lblSelectedHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedHeader.Location = new System.Drawing.Point(18, 12);
            this.lblSelectedHeader.Name = "lblSelectedHeader";
            this.lblSelectedHeader.Size = new System.Drawing.Size(290, 23);
            this.lblSelectedHeader.TabIndex = 0;
            this.lblSelectedHeader.Text = "Select a claim to view conversation";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.flpClaimList);
            this.panel1.Location = new System.Drawing.Point(12, 48);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(230, 440);
            this.panel1.TabIndex = 1;
            // 
            // myClaims
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlClaimDetails);
            this.Controls.Add(this.pnlYourClaims);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "myClaims";
            this.Size = new System.Drawing.Size(1280, 760);
            this.pnlYourClaims.ResumeLayout(false);
            this.pnlYourClaims.PerformLayout();
            this.pnlClaimDetails.ResumeLayout(false);
            this.pnlClaimDetails.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlYourClaims;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlClaimDetails;
        private System.Windows.Forms.FlowLayoutPanel flpClaimList;
        private System.Windows.Forms.Label lblSelectedHeader;
        private System.Windows.Forms.FlowLayoutPanel flpMessages;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtReply;
        private System.Windows.Forms.Panel panel1;
    }
}
