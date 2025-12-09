namespace StackLoad.Forms
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblDismissed = new System.Windows.Forms.Label();
            this.lblResolved = new System.Windows.Forms.Label();
            this.lblPending = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.grpDetail = new System.Windows.Forms.GroupBox();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnBlockUser = new System.Windows.Forms.Button();
            this.btnDeleteContent = new System.Windows.Forms.Button();
            this.btnDismiss = new System.Windows.Forms.Button();
            this.btnResolve = new System.Windows.Forms.Button();
            this.pnlDetailContent = new System.Windows.Forms.Panel();
            this.txtContent = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtReportedUser = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtReporter = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTargetTitle = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.lvReports = new System.Windows.Forms.ListView();
            this.chId = new System.Windows.Forms.ColumnHeader();
            this.chType = new System.Windows.Forms.ColumnHeader();
            this.chTarget = new System.Windows.Forms.ColumnHeader();
            this.chReporter = new System.Windows.Forms.ColumnHeader();
            this.chReportedUser = new System.Windows.Forms.ColumnHeader();
            this.chReason = new System.Windows.Forms.ColumnHeader();
            this.chDate = new System.Windows.Forms.ColumnHeader();
            this.chStatus = new System.Windows.Forms.ColumnHeader();
            this.pnlLeft.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpDetail.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.pnlDetailContent.SuspendLayout();
            this.grpList.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.grpStats);
            this.pnlLeft.Controls.Add(this.grpFilter);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(8);
            this.pnlLeft.Size = new System.Drawing.Size(320, 661);
            this.pnlLeft.TabIndex = 0;
            // 
            // grpStats
            // 
            this.grpStats.Controls.Add(this.lblDismissed);
            this.grpStats.Controls.Add(this.lblResolved);
            this.grpStats.Controls.Add(this.lblPending);
            this.grpStats.Controls.Add(this.lblTotal);
            this.grpStats.Controls.Add(this.label4);
            this.grpStats.Controls.Add(this.label3);
            this.grpStats.Controls.Add(this.label2);
            this.grpStats.Controls.Add(this.label1);
            this.grpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpStats.Location = new System.Drawing.Point(8, 220);
            this.grpStats.Name = "grpStats";
            this.grpStats.Size = new System.Drawing.Size(304, 150);
            this.grpStats.TabIndex = 1;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "처리 현황";
            // 
            // lblDismissed
            // 
            this.lblDismissed.AutoSize = true;
            this.lblDismissed.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.lblDismissed.ForeColor = System.Drawing.Color.Gray;
            this.lblDismissed.Location = new System.Drawing.Point(230, 110);
            this.lblDismissed.Name = "lblDismissed";
            this.lblDismissed.Size = new System.Drawing.Size(14, 15);
            this.lblDismissed.TabIndex = 7;
            this.lblDismissed.Text = "0";
            // 
            // lblResolved
            // 
            this.lblResolved.AutoSize = true;
            this.lblResolved.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.lblResolved.ForeColor = System.Drawing.Color.Blue;
            this.lblResolved.Location = new System.Drawing.Point(230, 80);
            this.lblResolved.Name = "lblResolved";
            this.lblResolved.Size = new System.Drawing.Size(14, 15);
            this.lblResolved.TabIndex = 6;
            this.lblResolved.Text = "0";
            // 
            // lblPending
            // 
            this.lblPending.AutoSize = true;
            this.lblPending.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.lblPending.ForeColor = System.Drawing.Color.Red;
            this.lblPending.Location = new System.Drawing.Point(230, 50);
            this.lblPending.Name = "lblPending";
            this.lblPending.Size = new System.Drawing.Size(14, 15);
            this.lblPending.TabIndex = 5;
            this.lblPending.Text = "0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(230, 20);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(14, 15);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "반려됨";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "처리 완료";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "처리 대기";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "전체 신고";
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.btnReset);
            this.grpFilter.Controls.Add(this.btnSearch);
            this.grpFilter.Controls.Add(this.txtSearch);
            this.grpFilter.Controls.Add(this.label7);
            this.grpFilter.Controls.Add(this.cboStatus);
            this.grpFilter.Controls.Add(this.label6);
            this.grpFilter.Controls.Add(this.cboType);
            this.grpFilter.Controls.Add(this.label5);
            this.grpFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFilter.Location = new System.Drawing.Point(8, 8);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(304, 212);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "신고 검색";
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(155, 170);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 30);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "초기화";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(22, 170);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 30);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "검색";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(22, 135);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(253, 21);
            this.txtSearch.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 115);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(147, 12);
            this.label7.TabIndex = 4;
            this.label7.Text = "검색어 (신고자/대상/사유)";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "전체",
            "처리 대기",
            "처리 완료",
            "반려됨"});
            this.cboStatus.Location = new System.Drawing.Point(22, 85);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(253, 20);
            this.cboStatus.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 12);
            this.label6.TabIndex = 2;
            this.label6.Text = "처리 상태";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.FormattingEnabled = true;
            this.cboType.Items.AddRange(new object[] {
            "전체",
            "게시글",
            "댓글"});
            this.cboType.Location = new System.Drawing.Point(22, 35);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(253, 20);
            this.cboType.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 12);
            this.label5.TabIndex = 0;
            this.label5.Text = "신고 유형";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.grpList);
            this.pnlMain.Controls.Add(this.grpDetail);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(320, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(8);
            this.pnlMain.Size = new System.Drawing.Size(664, 661);
            this.pnlMain.TabIndex = 1;
            // 
            // grpDetail
            // 
            this.grpDetail.Controls.Add(this.pnlDetailContent);
            this.grpDetail.Controls.Add(this.pnlActions);
            this.grpDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpDetail.Location = new System.Drawing.Point(8, 411);
            this.grpDetail.Name = "grpDetail";
            this.grpDetail.Size = new System.Drawing.Size(648, 242);
            this.grpDetail.TabIndex = 1;
            this.grpDetail.TabStop = false;
            this.grpDetail.Text = "신고 상세 정보";
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnBlockUser);
            this.pnlActions.Controls.Add(this.btnDeleteContent);
            this.pnlActions.Controls.Add(this.btnDismiss);
            this.pnlActions.Controls.Add(this.btnResolve);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlActions.Location = new System.Drawing.Point(498, 17);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Padding = new System.Windows.Forms.Padding(5);
            this.pnlActions.Size = new System.Drawing.Size(147, 222);
            this.pnlActions.TabIndex = 0;
            // 
            // btnBlockUser
            // 
            this.btnBlockUser.ForeColor = System.Drawing.Color.Red;
            this.btnBlockUser.Location = new System.Drawing.Point(8, 148);
            this.btnBlockUser.Name = "btnBlockUser";
            this.btnBlockUser.Size = new System.Drawing.Size(130, 30);
            this.btnBlockUser.TabIndex = 3;
            this.btnBlockUser.Text = "유저 차단";
            this.btnBlockUser.UseVisualStyleBackColor = true;
            this.btnBlockUser.Enabled = false;
            // 
            // btnDeleteContent
            // 
            this.btnDeleteContent.ForeColor = System.Drawing.Color.Red;
            this.btnDeleteContent.Location = new System.Drawing.Point(8, 112);
            this.btnDeleteContent.Name = "btnDeleteContent";
            this.btnDeleteContent.Size = new System.Drawing.Size(130, 30);
            this.btnDeleteContent.TabIndex = 2;
            this.btnDeleteContent.Text = "콘텐츠 삭제";
            this.btnDeleteContent.UseVisualStyleBackColor = true;
            this.btnDeleteContent.Enabled = false;
            // 
            // btnDismiss
            // 
            this.btnDismiss.Location = new System.Drawing.Point(8, 49);
            this.btnDismiss.Name = "btnDismiss";
            this.btnDismiss.Size = new System.Drawing.Size(130, 30);
            this.btnDismiss.TabIndex = 1;
            this.btnDismiss.Text = "신고 반려";
            this.btnDismiss.UseVisualStyleBackColor = true;
            this.btnDismiss.Click += new System.EventHandler(this.btnDismiss_Click);
            // 
            // btnResolve
            // 
            this.btnResolve.Location = new System.Drawing.Point(8, 13);
            this.btnResolve.Name = "btnResolve";
            this.btnResolve.Size = new System.Drawing.Size(130, 30);
            this.btnResolve.TabIndex = 0;
            this.btnResolve.Text = "신고 처리 (완료)";
            this.btnResolve.UseVisualStyleBackColor = true;
            this.btnResolve.Click += new System.EventHandler(this.btnResolve_Click);
            // 
            // pnlDetailContent
            // 
            this.pnlDetailContent.Controls.Add(this.txtContent);
            this.pnlDetailContent.Controls.Add(this.label12);
            this.pnlDetailContent.Controls.Add(this.txtReportedUser);
            this.pnlDetailContent.Controls.Add(this.label11);
            this.pnlDetailContent.Controls.Add(this.txtReporter);
            this.pnlDetailContent.Controls.Add(this.label10);
            this.pnlDetailContent.Controls.Add(this.txtReason);
            this.pnlDetailContent.Controls.Add(this.label9);
            this.pnlDetailContent.Controls.Add(this.txtTargetTitle);
            this.pnlDetailContent.Controls.Add(this.label8);
            this.pnlDetailContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetailContent.Location = new System.Drawing.Point(3, 17);
            this.pnlDetailContent.Name = "pnlDetailContent";
            this.pnlDetailContent.Size = new System.Drawing.Size(495, 222);
            this.pnlDetailContent.TabIndex = 1;
            // 
            // txtContent
            // 
            this.txtContent.Location = new System.Drawing.Point(18, 115);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.ReadOnly = true;
            this.txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContent.Size = new System.Drawing.Size(460, 95);
            this.txtContent.TabIndex = 9;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(16, 100);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(57, 12);
            this.label12.TabIndex = 8;
            this.label12.Text = "상세 내용";
            // 
            // txtReportedUser
            // 
            this.txtReportedUser.Location = new System.Drawing.Point(260, 71);
            this.txtReportedUser.Name = "txtReportedUser";
            this.txtReportedUser.ReadOnly = true;
            this.txtReportedUser.Size = new System.Drawing.Size(218, 21);
            this.txtReportedUser.TabIndex = 7;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(258, 56);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 12);
            this.label11.TabIndex = 6;
            this.label11.Text = "신고 대상자";
            // 
            // txtReporter
            // 
            this.txtReporter.Location = new System.Drawing.Point(18, 71);
            this.txtReporter.Name = "txtReporter";
            this.txtReporter.ReadOnly = true;
            this.txtReporter.Size = new System.Drawing.Size(220, 21);
            this.txtReporter.TabIndex = 5;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(16, 56);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 12);
            this.label10.TabIndex = 4;
            this.label10.Text = "신고자";
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(260, 27);
            this.txtReason.Name = "txtReason";
            this.txtReason.ReadOnly = true;
            this.txtReason.Size = new System.Drawing.Size(218, 21);
            this.txtReason.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(258, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 12);
            this.label9.TabIndex = 2;
            this.label9.Text = "신고 사유";
            // 
            // txtTargetTitle
            // 
            this.txtTargetTitle.Location = new System.Drawing.Point(18, 27);
            this.txtTargetTitle.Name = "txtTargetTitle";
            this.txtTargetTitle.ReadOnly = true;
            this.txtTargetTitle.Size = new System.Drawing.Size(220, 21);
            this.txtTargetTitle.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(16, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 12);
            this.label8.TabIndex = 0;
            this.label8.Text = "신고 대상";
            // 
            // grpList
            // 
            this.grpList.Controls.Add(this.lvReports);
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.Location = new System.Drawing.Point(8, 8);
            this.grpList.Name = "grpList";
            this.grpList.Size = new System.Drawing.Size(648, 403);
            this.grpList.TabIndex = 0;
            this.grpList.TabStop = false;
            this.grpList.Text = "신고 목록";
            // 
            // lvReports
            // 
            this.lvReports.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chId,
            this.chType,
            this.chTarget,
            this.chReporter,
            this.chReportedUser,
            this.chReason,
            this.chDate,
            this.chStatus});
            this.lvReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvReports.FullRowSelect = true;
            this.lvReports.GridLines = true;
            this.lvReports.HideSelection = false;
            this.lvReports.Location = new System.Drawing.Point(3, 17);
            this.lvReports.MultiSelect = false;
            this.lvReports.Name = "lvReports";
            this.lvReports.Size = new System.Drawing.Size(642, 383);
            this.lvReports.TabIndex = 0;
            this.lvReports.UseCompatibleStateImageBehavior = false;
            this.lvReports.View = System.Windows.Forms.View.Details;
            this.lvReports.SelectedIndexChanged += new System.EventHandler(this.lvReports_SelectedIndexChanged);
            // 
            // chId
            // 
            this.chId.Text = "ID";
            this.chId.Width = 40;
            // 
            // chType
            // 
            this.chType.Text = "유형";
            this.chType.Width = 60;
            // 
            // chTarget
            // 
            this.chTarget.Text = "대상";
            this.chTarget.Width = 120;
            // 
            // chReporter
            // 
            this.chReporter.Text = "신고자";
            this.chReporter.Width = 80;
            // 
            // chReportedUser
            // 
            this.chReportedUser.Text = "신고대상자";
            this.chReportedUser.Width = 80;
            // 
            // chReason
            // 
            this.chReason.Text = "사유";
            this.chReason.Width = 120;
            // 
            // chDate
            // 
            this.chDate.Text = "날짜";
            this.chDate.Width = 100;
            // 
            // chStatus
            // 
            this.chStatus.Text = "상태";
            this.chStatus.Width = 70;
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlLeft);
            this.Name = "ReportForm";
            this.Text = "신고 관리";
            this.pnlLeft.ResumeLayout(false);
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpDetail.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.pnlDetailContent.ResumeLayout(false);
            this.pnlDetailContent.PerformLayout();
            this.grpList.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox grpDetail;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.ListView lvReports;
        private System.Windows.Forms.ColumnHeader chId;
        private System.Windows.Forms.ColumnHeader chType;
        private System.Windows.Forms.ColumnHeader chTarget;
        private System.Windows.Forms.ColumnHeader chReporter;
        private System.Windows.Forms.ColumnHeader chReportedUser;
        private System.Windows.Forms.ColumnHeader chReason;
        private System.Windows.Forms.ColumnHeader chDate;
        private System.Windows.Forms.ColumnHeader chStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPending;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDismissed;
        private System.Windows.Forms.Label lblResolved;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Panel pnlDetailContent;
        private System.Windows.Forms.Button btnBlockUser;
        private System.Windows.Forms.Button btnDeleteContent;
        private System.Windows.Forms.Button btnDismiss;
        private System.Windows.Forms.Button btnResolve;
        private System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtReportedUser;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtReporter;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtTargetTitle;
        private System.Windows.Forms.Label label8;
    }
}
