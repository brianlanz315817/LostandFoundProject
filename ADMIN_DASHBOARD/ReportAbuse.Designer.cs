namespace LostandFoundProject.ADMIN_DASHBOARD
{
    partial class ReportAbuse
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblOpen = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblReview = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblResolved = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlTable = new System.Windows.Forms.Panel();
            this.dtgReports = new System.Windows.Forms.DataGridView();
            this.colReportID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnResolved = new System.Windows.Forms.Button();
            this.btnReview = new System.Windows.Forms.Button();
            this.btnOpenTab = new System.Windows.Forms.Button();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.btnRejectWarn = new System.Windows.Forms.Button();
            this.btnUnderReview = new System.Windows.Forms.Button();
            this.btnDismiss = new System.Windows.Forms.Button();
            this.lblDetailSub = new System.Windows.Forms.Label();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnTabView = new System.Windows.Forms.Button();
            this.btnTabReport = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgReports)).BeginInit();
            this.pnlDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(248)))), ((int)(((byte)(240)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblOpen);
            this.panel1.Location = new System.Drawing.Point(25, 141);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(280, 80);
            this.panel1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Open Reports";
            // 
            // lblOpen
            // 
            this.lblOpen.AutoSize = true;
            this.lblOpen.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblOpen.Location = new System.Drawing.Point(4, 26);
            this.lblOpen.Name = "lblOpen";
            this.lblOpen.Size = new System.Drawing.Size(40, 47);
            this.lblOpen.TabIndex = 5;
            this.lblOpen.Text = "0";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(248)))), ((int)(((byte)(240)))));
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblReview);
            this.panel2.Location = new System.Drawing.Point(337, 141);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(280, 80);
            this.panel2.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(7, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Under Review";
            // 
            // lblReview
            // 
            this.lblReview.AutoSize = true;
            this.lblReview.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(82)))), ((int)(((byte)(0)))));
            this.lblReview.Location = new System.Drawing.Point(2, 24);
            this.lblReview.Name = "lblReview";
            this.lblReview.Size = new System.Drawing.Size(40, 47);
            this.lblReview.TabIndex = 6;
            this.lblReview.Text = "0";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(248)))), ((int)(((byte)(240)))));
            this.panel3.Controls.Add(this.lblResolved);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(649, 141);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(280, 80);
            this.panel3.TabIndex = 4;
            // 
            // lblResolved
            // 
            this.lblResolved.AutoSize = true;
            this.lblResolved.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResolved.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(108)))), ((int)(((byte)(46)))));
            this.lblResolved.Location = new System.Drawing.Point(3, 24);
            this.lblResolved.Name = "lblResolved";
            this.lblResolved.Size = new System.Drawing.Size(40, 47);
            this.lblResolved.TabIndex = 7;
            this.lblResolved.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(7, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Resolved";
            // 
            // pnlTable
            // 
            this.pnlTable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTable.Controls.Add(this.dtgReports);
            this.pnlTable.Controls.Add(this.btnResolved);
            this.pnlTable.Controls.Add(this.btnReview);
            this.pnlTable.Controls.Add(this.btnOpenTab);
            this.pnlTable.Location = new System.Drawing.Point(26, 236);
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Size = new System.Drawing.Size(903, 248);
            this.pnlTable.TabIndex = 5;
            // 
            // dtgReports
            // 
            this.dtgReports.AllowUserToAddRows = false;
            this.dtgReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgReports.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgReports.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dtgReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgReports.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReportID,
            this.colType,
            this.colSubject,
            this.colReportedBy,
            this.colDate,
            this.colStatus});
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(248)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgReports.DefaultCellStyle = dataGridViewCellStyle12;
            this.dtgReports.EnableHeadersVisualStyles = false;
            this.dtgReports.Location = new System.Drawing.Point(19, 53);
            this.dtgReports.Name = "dtgReports";
            this.dtgReports.ReadOnly = true;
            this.dtgReports.RowHeadersVisible = false;
            this.dtgReports.RowTemplate.Height = 46;
            this.dtgReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgReports.Size = new System.Drawing.Size(864, 180);
            this.dtgReports.TabIndex = 3;
            this.dtgReports.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgReports_CellClick);
            // 
            // colReportID
            // 
            this.colReportID.HeaderText = "Report ID";
            this.colReportID.Name = "colReportID";
            this.colReportID.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colSubject
            // 
            this.colSubject.HeaderText = "Subject";
            this.colSubject.Name = "colSubject";
            this.colSubject.ReadOnly = true;
            // 
            // colReportedBy
            // 
            this.colReportedBy.HeaderText = "Reported by";
            this.colReportedBy.Name = "colReportedBy";
            this.colReportedBy.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // btnResolved
            // 
            this.btnResolved.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(244)))), ((int)(((byte)(231)))));
            this.btnResolved.FlatAppearance.BorderSize = 0;
            this.btnResolved.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResolved.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResolved.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnResolved.Location = new System.Drawing.Point(401, 8);
            this.btnResolved.Name = "btnResolved";
            this.btnResolved.Size = new System.Drawing.Size(185, 38);
            this.btnResolved.TabIndex = 2;
            this.btnResolved.Text = "Resolved";
            this.btnResolved.UseVisualStyleBackColor = false;
            this.btnResolved.Click += new System.EventHandler(this.btnResolved_Click);
            // 
            // btnReview
            // 
            this.btnReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(247)))), ((int)(((byte)(224)))));
            this.btnReview.FlatAppearance.BorderSize = 0;
            this.btnReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnReview.Location = new System.Drawing.Point(210, 8);
            this.btnReview.Name = "btnReview";
            this.btnReview.Size = new System.Drawing.Size(185, 38);
            this.btnReview.TabIndex = 1;
            this.btnReview.Text = "Under Review";
            this.btnReview.UseVisualStyleBackColor = false;
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            // 
            // btnOpenTab
            // 
            this.btnOpenTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnOpenTab.FlatAppearance.BorderSize = 0;
            this.btnOpenTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenTab.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenTab.ForeColor = System.Drawing.Color.White;
            this.btnOpenTab.Location = new System.Drawing.Point(19, 8);
            this.btnOpenTab.Name = "btnOpenTab";
            this.btnOpenTab.Size = new System.Drawing.Size(185, 38);
            this.btnOpenTab.TabIndex = 0;
            this.btnOpenTab.Text = "Open";
            this.btnOpenTab.UseVisualStyleBackColor = false;
            this.btnOpenTab.Click += new System.EventHandler(this.btnOpenTab_Click_1);
            // 
            // pnlDetails
            // 
            this.pnlDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetails.Controls.Add(this.btnRejectWarn);
            this.pnlDetails.Controls.Add(this.btnUnderReview);
            this.pnlDetails.Controls.Add(this.btnDismiss);
            this.pnlDetails.Controls.Add(this.lblDetailSub);
            this.pnlDetails.Controls.Add(this.lblDetailTitle);
            this.pnlDetails.Location = new System.Drawing.Point(26, 504);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(903, 100);
            this.pnlDetails.TabIndex = 4;
            // 
            // btnRejectWarn
            // 
            this.btnRejectWarn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnRejectWarn.FlatAppearance.BorderSize = 0;
            this.btnRejectWarn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectWarn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectWarn.ForeColor = System.Drawing.Color.White;
            this.btnRejectWarn.Location = new System.Drawing.Point(668, 27);
            this.btnRejectWarn.Name = "btnRejectWarn";
            this.btnRejectWarn.Size = new System.Drawing.Size(215, 38);
            this.btnRejectWarn.TabIndex = 4;
            this.btnRejectWarn.Text = "Reject Claim and Warn User";
            this.btnRejectWarn.UseVisualStyleBackColor = false;
            this.btnRejectWarn.Click += new System.EventHandler(this.btnRejectWarn_Click);
            // 
            // btnUnderReview
            // 
            this.btnUnderReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(61)))), ((int)(((byte)(46)))));
            this.btnUnderReview.FlatAppearance.BorderSize = 0;
            this.btnUnderReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnderReview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnderReview.ForeColor = System.Drawing.Color.White;
            this.btnUnderReview.Location = new System.Drawing.Point(500, 27);
            this.btnUnderReview.Name = "btnUnderReview";
            this.btnUnderReview.Size = new System.Drawing.Size(160, 38);
            this.btnUnderReview.TabIndex = 3;
            this.btnUnderReview.Text = "Mark Under Review";
            this.btnUnderReview.UseVisualStyleBackColor = false;
            this.btnUnderReview.Click += new System.EventHandler(this.btnUnderReview_Click);
            // 
            // btnDismiss
            // 
            this.btnDismiss.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnDismiss.FlatAppearance.BorderSize = 0;
            this.btnDismiss.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDismiss.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDismiss.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnDismiss.Location = new System.Drawing.Point(392, 27);
            this.btnDismiss.Name = "btnDismiss";
            this.btnDismiss.Size = new System.Drawing.Size(100, 38);
            this.btnDismiss.TabIndex = 2;
            this.btnDismiss.Text = "Dismiss";
            this.btnDismiss.UseVisualStyleBackColor = false;
            this.btnDismiss.Click += new System.EventHandler(this.btnDismiss_Click);
            // 
            // lblDetailSub
            // 
            this.lblDetailSub.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDetailSub.Location = new System.Drawing.Point(16, 49);
            this.lblDetailSub.Name = "lblDetailSub";
            this.lblDetailSub.Size = new System.Drawing.Size(328, 40);
            this.lblDetailSub.TabIndex = 1;
            this.lblDetailSub.Text = "Claimant: Xavier Louise Roslin · Item: Sony Headset 1000XM5 · Proof photo does no" +
    "t match the item.";
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.AutoSize = true;
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(14, 12);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(288, 30);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "RPT-0003 · Suspicious claim\t";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(192, 37);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "Report Abuse";
            // 
            // btnTabView
            // 
            this.btnTabView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabView.FlatAppearance.BorderSize = 0;
            this.btnTabView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabView.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTabView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabView.Location = new System.Drawing.Point(181, 81);
            this.btnTabView.Name = "btnTabView";
            this.btnTabView.Size = new System.Drawing.Size(150, 38);
            this.btnTabView.TabIndex = 8;
            this.btnTabView.Text = "View Reports";
            this.btnTabView.UseVisualStyleBackColor = false;
            this.btnTabView.Click += new System.EventHandler(this.btnTabView_Click);
            // 
            // btnTabReport
            // 
            this.btnTabReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnTabReport.FlatAppearance.BorderSize = 0;
            this.btnTabReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabReport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTabReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnTabReport.Location = new System.Drawing.Point(25, 81);
            this.btnTabReport.Name = "btnTabReport";
            this.btnTabReport.Size = new System.Drawing.Size(150, 38);
            this.btnTabReport.TabIndex = 7;
            this.btnTabReport.Text = "Report Abuse";
            this.btnTabReport.UseVisualStyleBackColor = false;
            this.btnTabReport.Click += new System.EventHandler(this.btnTabReport_Click);
            // 
            // ReportAbuse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnTabView);
            this.Controls.Add(this.btnTabReport);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.pnlTable);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Location = new System.Drawing.Point(63, 188);
            this.Name = "ReportAbuse";
            this.Size = new System.Drawing.Size(1044, 721);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgReports)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblOpen;
        private System.Windows.Forms.Label lblReview;
        private System.Windows.Forms.Label lblResolved;
        private System.Windows.Forms.Panel pnlTable;
        private System.Windows.Forms.Button btnResolved;
        private System.Windows.Forms.Button btnReview;
        private System.Windows.Forms.Button btnOpenTab;
        private System.Windows.Forms.DataGridView dtgReports;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblDetailSub;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Button btnRejectWarn;
        private System.Windows.Forms.Button btnUnderReview;
        private System.Windows.Forms.Button btnDismiss;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnTabView;
        private System.Windows.Forms.Button btnTabReport;
    }
}
