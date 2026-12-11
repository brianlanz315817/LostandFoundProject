namespace LostandFoundProject
{
    partial class Verification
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtgClaims = new System.Windows.Forms.DataGridView();
            this.ClaimId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Item = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Claimant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Action = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnApproved = new System.Windows.Forms.Button();
            this.btnPendings = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.pnlClaims = new System.Windows.Forms.Panel();
            this.picClaimProof = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.txtProof = new LostandFoundProject.PlaceHolderText();
            this.txtClaimnant = new LostandFoundProject.PlaceHolderText();
            this.txtItem = new LostandFoundProject.PlaceHolderText();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgClaims)).BeginInit();
            this.pnlClaims.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picClaimProof)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dtgClaims);
            this.panel1.Controls.Add(this.btnReject);
            this.panel1.Controls.Add(this.btnApproved);
            this.panel1.Controls.Add(this.btnPendings);
            this.panel1.Location = new System.Drawing.Point(63, 105);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(903, 309);
            this.panel1.TabIndex = 28;
            // 
            // dtgClaims
            // 
            this.dtgClaims.AllowUserToAddRows = false;
            this.dtgClaims.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgClaims.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgClaims.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgClaims.ColumnHeadersHeight = 40;
            this.dtgClaims.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ClaimId,
            this.Item,
            this.Claimant,
            this.Date,
            this.Action});
            this.dtgClaims.EnableHeadersVisualStyles = false;
            this.dtgClaims.Location = new System.Drawing.Point(18, 57);
            this.dtgClaims.Name = "dtgClaims";
            this.dtgClaims.ReadOnly = true;
            this.dtgClaims.RowHeadersVisible = false;
            this.dtgClaims.RowTemplate.Height = 46;
            this.dtgClaims.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgClaims.Size = new System.Drawing.Size(864, 230);
            this.dtgClaims.TabIndex = 26;
            this.dtgClaims.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgClaims_CellContentClick_1);
            // 
            // ClaimId
            // 
            this.ClaimId.HeaderText = "Claim ID";
            this.ClaimId.Name = "ClaimId";
            this.ClaimId.ReadOnly = true;
            // 
            // Item
            // 
            this.Item.HeaderText = "Item";
            this.Item.Name = "Item";
            this.Item.ReadOnly = true;
            // 
            // Claimant
            // 
            this.Claimant.HeaderText = "Claimnant";
            this.Claimant.Name = "Claimant";
            this.Claimant.ReadOnly = true;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            // 
            // Action
            // 
            this.Action.HeaderText = "Action";
            this.Action.Name = "Action";
            this.Action.ReadOnly = true;
            // 
            // btnReject
            // 
            this.btnReject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnReject.FlatAppearance.BorderSize = 0;
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnReject.Location = new System.Drawing.Point(400, 13);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(185, 38);
            this.btnReject.TabIndex = 25;
            this.btnReject.Text = "Rejected";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // btnApproved
            // 
            this.btnApproved.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(244)))), ((int)(((byte)(231)))));
            this.btnApproved.FlatAppearance.BorderSize = 0;
            this.btnApproved.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproved.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproved.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnApproved.Location = new System.Drawing.Point(209, 13);
            this.btnApproved.Name = "btnApproved";
            this.btnApproved.Size = new System.Drawing.Size(185, 38);
            this.btnApproved.TabIndex = 24;
            this.btnApproved.Text = "Approved";
            this.btnApproved.UseVisualStyleBackColor = false;
            this.btnApproved.Click += new System.EventHandler(this.btnApproved_Click_1);
            // 
            // btnPendings
            // 
            this.btnPendings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(226)))), ((int)(((byte)(255)))));
            this.btnPendings.FlatAppearance.BorderSize = 0;
            this.btnPendings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPendings.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPendings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnPendings.Location = new System.Drawing.Point(18, 13);
            this.btnPendings.Name = "btnPendings";
            this.btnPendings.Size = new System.Drawing.Size(185, 38);
            this.btnPendings.TabIndex = 23;
            this.btnPendings.Text = "Pending Claims";
            this.btnPendings.UseVisualStyleBackColor = false;
            this.btnPendings.Click += new System.EventHandler(this.btnPendings_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.label1.Location = new System.Drawing.Point(113, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 37);
            this.label1.TabIndex = 27;
            this.label1.Text = "Claim Verification";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 30);
            this.label2.TabIndex = 0;
            this.label2.Text = "Claim Details";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(276, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 28);
            this.label3.TabIndex = 2;
            this.label3.Text = "Item: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(235, 129);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 28);
            this.label5.TabIndex = 4;
            this.label5.Text = "Claimant: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(272, 172);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 28);
            this.label7.TabIndex = 6;
            this.label7.Text = "Proof:";
            // 
            // button13
            // 
            this.button13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button13.ForeColor = System.Drawing.Color.White;
            this.button13.Location = new System.Drawing.Point(637, 78);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(210, 44);
            this.button13.TabIndex = 8;
            this.button13.Text = "Approve";
            this.button13.UseVisualStyleBackColor = false;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // button14
            // 
            this.button14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button14.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button14.ForeColor = System.Drawing.Color.White;
            this.button14.Location = new System.Drawing.Point(637, 127);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(210, 44);
            this.button14.TabIndex = 9;
            this.button14.Text = "Reject ";
            this.button14.UseVisualStyleBackColor = false;
            this.button14.Click += new System.EventHandler(this.button14_Click);
            // 
            // button15
            // 
            this.button15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button15.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.button15.Location = new System.Drawing.Point(637, 176);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(210, 44);
            this.button15.TabIndex = 10;
            this.button15.Text = "Request More Info ";
            this.button15.UseVisualStyleBackColor = false;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // pnlClaims
            // 
            this.pnlClaims.BackColor = System.Drawing.Color.White;
            this.pnlClaims.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlClaims.Controls.Add(this.txtProof);
            this.pnlClaims.Controls.Add(this.txtClaimnant);
            this.pnlClaims.Controls.Add(this.txtItem);
            this.pnlClaims.Controls.Add(this.button15);
            this.pnlClaims.Controls.Add(this.button14);
            this.pnlClaims.Controls.Add(this.button13);
            this.pnlClaims.Controls.Add(this.label7);
            this.pnlClaims.Controls.Add(this.label5);
            this.pnlClaims.Controls.Add(this.label3);
            this.pnlClaims.Controls.Add(this.picClaimProof);
            this.pnlClaims.Controls.Add(this.label2);
            this.pnlClaims.Location = new System.Drawing.Point(63, 439);
            this.pnlClaims.Name = "pnlClaims";
            this.pnlClaims.Size = new System.Drawing.Size(903, 265);
            this.pnlClaims.TabIndex = 29;
            // 
            // picClaimProof
            // 
            this.picClaimProof.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picClaimProof.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picClaimProof.Location = new System.Drawing.Point(32, 61);
            this.picClaimProof.Name = "picClaimProof";
            this.picClaimProof.Size = new System.Drawing.Size(185, 180);
            this.picClaimProof.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picClaimProof.TabIndex = 1;
            this.picClaimProof.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::LostandFoundProject.Properties.Resources.document__1_;
            this.pictureBox3.Location = new System.Drawing.Point(42, 20);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(64, 64);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 30;
            this.pictureBox3.TabStop = false;
            // 
            // txtProof
            // 
            this.txtProof.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProof.Location = new System.Drawing.Point(357, 179);
            this.txtProof.Name = "txtProof";
            this.txtProof.PlaceholderText = "";
            this.txtProof.Size = new System.Drawing.Size(228, 25);
            this.txtProof.TabIndex = 13;
            // 
            // txtClaimnant
            // 
            this.txtClaimnant.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClaimnant.Location = new System.Drawing.Point(357, 136);
            this.txtClaimnant.Name = "txtClaimnant";
            this.txtClaimnant.PlaceholderText = "";
            this.txtClaimnant.Size = new System.Drawing.Size(228, 25);
            this.txtClaimnant.TabIndex = 12;
            // 
            // txtItem
            // 
            this.txtItem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItem.Location = new System.Drawing.Point(357, 94);
            this.txtItem.Name = "txtItem";
            this.txtItem.PlaceholderText = "";
            this.txtItem.Size = new System.Drawing.Size(228, 25);
            this.txtItem.TabIndex = 11;
            // 
            // Verification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pnlClaims);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Name = "Verification";
            this.Size = new System.Drawing.Size(1280, 760);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgClaims)).EndInit();
            this.pnlClaims.ResumeLayout(false);
            this.pnlClaims.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picClaimProof)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnApproved;
        private System.Windows.Forms.Button btnPendings;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox picClaimProof;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button15;
        private LostandFoundProject.PlaceHolderText txtItem;
        private LostandFoundProject.PlaceHolderText txtClaimnant;
        private System.Windows.Forms.Panel pnlClaims;
        private LostandFoundProject.PlaceHolderText txtProof;
        private System.Windows.Forms.DataGridView dtgClaims;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClaimId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item;
        private System.Windows.Forms.DataGridViewTextBoxColumn Claimant;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewButtonColumn Action;
    }
}
