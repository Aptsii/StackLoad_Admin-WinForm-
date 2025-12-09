namespace StackLoad
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuUserManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCommunity = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTechStack = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDataSync = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStats = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExitApp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuUserManagement,
            this.menuCommunity,
            this.menuTechStack,
            this.menuLog,
            this.menuReport,
            this.menuStats,
            this.menuDataSync,
            this.menuExit});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuUserManagement
            // 
            this.menuUserManagement.Name = "menuUserManagement";
            this.menuUserManagement.Size = new System.Drawing.Size(87, 20);
            this.menuUserManagement.Text = "유저 관리(&U)";
            this.menuUserManagement.Click += new System.EventHandler(this.menuUserManagement_Click);
            // 
            // menuCommunity
            // 
            this.menuCommunity.Name = "menuCommunity";
            this.menuCommunity.Size = new System.Drawing.Size(83, 20);
            this.menuCommunity.Text = "커뮤니티(&C)";
            this.menuCommunity.Click += new System.EventHandler(this.menuCommunity_Click);
            // 
            // menuTechStack
            // 
            this.menuTechStack.Name = "menuTechStack";
            this.menuTechStack.Size = new System.Drawing.Size(85, 20);
            this.menuTechStack.Text = "기술 목록(&T)";
            this.menuTechStack.Click += new System.EventHandler(this.menuTechStack_Click);
            // 
            // menuDataSync
            // 
            this.menuDataSync.Name = "menuDataSync";
            this.menuDataSync.Size = new System.Drawing.Size(112, 20);
            this.menuDataSync.Text = "데이터 동기화(&D)";
            this.menuDataSync.Click += new System.EventHandler(this.menuDataSync_Click);
            // 
            // menuLog
            // 
            this.menuLog.Name = "menuLog";
            this.menuLog.Size = new System.Drawing.Size(57, 20);
            this.menuLog.Text = "로그(&L)";
            this.menuLog.Click += new System.EventHandler(this.menuLog_Click);
            // 
            // menuStats
            // 
            this.menuStats.Name = "menuStats";
            this.menuStats.Size = new System.Drawing.Size(58, 20);
            this.menuStats.Text = "통계(&S)";
            this.menuStats.Click += new System.EventHandler(this.menuStats_Click);
            // 
            // menuReport
            // 
            this.menuReport.Name = "menuReport";
            this.menuReport.Size = new System.Drawing.Size(86, 20);
            this.menuReport.Text = "신고 관리(&R)";
            this.menuReport.Click += new System.EventHandler(this.menuReport_Click);
            // 
            // menuExit
            // 
            this.menuExit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuExitApp});
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(58, 20);
            this.menuExit.Text = "종료(&X)";
            // 
            // menuExitApp
            // 
            this.menuExitApp.Name = "menuExitApp";
            this.menuExitApp.Size = new System.Drawing.Size(150, 22);
            this.menuExitApp.Text = "프로그램 종료";
            this.menuExitApp.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "개발 사이트 관리 (Forms)";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuUserManagement;
        private System.Windows.Forms.ToolStripMenuItem menuCommunity;
        private System.Windows.Forms.ToolStripMenuItem menuTechStack;
        private System.Windows.Forms.ToolStripMenuItem menuDataSync;
        private System.Windows.Forms.ToolStripMenuItem menuLog;
        private System.Windows.Forms.ToolStripMenuItem menuStats;
        private System.Windows.Forms.ToolStripMenuItem menuReport;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuExitApp;
    }
}

