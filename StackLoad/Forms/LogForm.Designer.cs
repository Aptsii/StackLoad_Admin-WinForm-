namespace StackLoad.Forms
{
    partial class LogForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblTotalTechs = new System.Windows.Forms.Label();
            this.lblTotalPosts = new System.Windows.Forms.Label();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.grpActivity = new System.Windows.Forms.GroupBox();
            this.activityListView = new System.Windows.Forms.ListView();
            this.columnHeaderType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderContent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelTop.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.grpActivity.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.grpStats);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(8);
            this.panelTop.Size = new System.Drawing.Size(800, 120);
            this.panelTop.TabIndex = 0;
            // 
            // grpStats
            // 
            this.grpStats.Controls.Add(this.lblTotalTechs);
            this.grpStats.Controls.Add(this.lblTotalPosts);
            this.grpStats.Controls.Add(this.lblTotalUsers);
            this.grpStats.Controls.Add(this.label3);
            this.grpStats.Controls.Add(this.label2);
            this.grpStats.Controls.Add(this.label1);
            this.grpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpStats.Location = new System.Drawing.Point(8, 8);
            this.grpStats.Name = "grpStats";
            this.grpStats.Size = new System.Drawing.Size(784, 104);
            this.grpStats.TabIndex = 0;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "전체 현황";
            // 
            // lblTotalTechs
            // 
            this.lblTotalTechs.AutoSize = true;
            this.lblTotalTechs.Font = new System.Drawing.Font("Malgun Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTotalTechs.ForeColor = System.Drawing.Color.Purple;
            this.lblTotalTechs.Location = new System.Drawing.Point(600, 45);
            this.lblTotalTechs.Name = "lblTotalTechs";
            this.lblTotalTechs.Size = new System.Drawing.Size(32, 37);
            this.lblTotalTechs.TabIndex = 5;
            this.lblTotalTechs.Text = "0";
            // 
            // lblTotalPosts
            // 
            this.lblTotalPosts.AutoSize = true;
            this.lblTotalPosts.Font = new System.Drawing.Font("Malgun Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTotalPosts.ForeColor = System.Drawing.Color.Green;
            this.lblTotalPosts.Location = new System.Drawing.Point(350, 45);
            this.lblTotalPosts.Name = "lblTotalPosts";
            this.lblTotalPosts.Size = new System.Drawing.Size(32, 37);
            this.lblTotalPosts.TabIndex = 4;
            this.lblTotalPosts.Text = "0";
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.AutoSize = true;
            this.lblTotalUsers.Font = new System.Drawing.Font("Malgun Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTotalUsers.ForeColor = System.Drawing.Color.Blue;
            this.lblTotalUsers.Location = new System.Drawing.Point(100, 45);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(32, 37);
            this.lblTotalUsers.TabIndex = 3;
            this.lblTotalUsers.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(550, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "전체 기술 수";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(300, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "전체 게시글 수";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(50, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "전체 유저 수";
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.grpActivity);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 120);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(8);
            this.panelMain.Size = new System.Drawing.Size(800, 330);
            this.panelMain.TabIndex = 1;
            // 
            // grpActivity
            // 
            this.grpActivity.Controls.Add(this.activityListView);
            this.grpActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpActivity.Location = new System.Drawing.Point(8, 8);
            this.grpActivity.Name = "grpActivity";
            this.grpActivity.Size = new System.Drawing.Size(784, 314);
            this.grpActivity.TabIndex = 0;
            this.grpActivity.TabStop = false;
            this.grpActivity.Text = "최근 활동 (신규 가입 및 게시글)";
            // 
            // activityListView
            // 
            this.activityListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderType,
            this.columnHeaderContent,
            this.columnHeaderDate});
            this.activityListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.activityListView.FullRowSelect = true;
            this.activityListView.GridLines = true;
            this.activityListView.HideSelection = false;
            this.activityListView.Location = new System.Drawing.Point(3, 17);
            this.activityListView.MultiSelect = false;
            this.activityListView.Name = "activityListView";
            this.activityListView.Size = new System.Drawing.Size(778, 294);
            this.activityListView.TabIndex = 0;
            this.activityListView.UseCompatibleStateImageBehavior = false;
            this.activityListView.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderType
            // 
            this.columnHeaderType.Text = "구분";
            this.columnHeaderType.Width = 100;
            // 
            // columnHeaderContent
            // 
            this.columnHeaderContent.Text = "내용";
            this.columnHeaderContent.Width = 400;
            // 
            // columnHeaderDate
            // 
            this.columnHeaderDate.Text = "일시";
            this.columnHeaderDate.Width = 150;
            // 
            // LogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.Name = "LogForm";
            this.Text = "LogForm";
            this.panelTop.ResumeLayout(false);
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.grpActivity.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalTechs;
        private System.Windows.Forms.Label lblTotalPosts;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.GroupBox grpActivity;
        private System.Windows.Forms.ListView activityListView;
        private System.Windows.Forms.ColumnHeader columnHeaderType;
        private System.Windows.Forms.ColumnHeader columnHeaderContent;
        private System.Windows.Forms.ColumnHeader columnHeaderDate;
    }
}
