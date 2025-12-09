using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StackLoad.Models;

namespace StackLoad.Forms
{
    public partial class ReportForm : Form
    {
        private List<Report> allReports = new List<Report>();
        private Dictionary<string, string> userMap = new Dictionary<string, string>(); // ID -> Name
        private Dictionary<int, string> postAuthorMap = new Dictionary<int, string>(); // PostID -> AuthorID
        private Dictionary<int, string> commentAuthorMap = new Dictionary<int, string>(); // CommentID -> AuthorID

        public ReportForm()
        {
            InitializeComponent();
            InitializeCustomSettings();
            LoadDataAsync();
        }

        private void InitializeCustomSettings()
        {
            // Initial ComboBox Values
            cboType.SelectedIndex = 0; // All
            cboStatus.SelectedIndex = 0; // All
            
            // Allow double click to view details
            lvReports.DoubleClick += lvReports_DoubleClick;
        }

        private async void lvReports_DoubleClick(object sender, EventArgs e)
        {
            if (lvReports.SelectedItems.Count == 0) return;
            var report = lvReports.SelectedItems[0].Tag as Report;
            if (report == null) return;

            try
            {
                string typeStr = "";
                string idStr = "";
                string titleStr = "";
                string authorName = "";
                string dateStr = "";
                string contentStr = "";

                if (report.PostId.HasValue)
                {
                    typeStr = "게시글";
                    idStr = report.PostId.Value.ToString();
                    var post = await SupabaseClass.Instance.GetPostAsync(report.PostId.Value);
                    if (post != null)
                    {
                        titleStr = post.Title;
                        contentStr = post.Content; // Using the newly added property
                        dateStr = post.Date.ToString("yyyy-MM-dd HH:mm");
                        
                        string authorId = post.Author;
                        if (!string.IsNullOrEmpty(authorId) && userMap.ContainsKey(authorId))
                            authorName = userMap[authorId];
                        else
                            authorName = authorId;
                    }
                }
                else if (report.CommentId.HasValue)
                {
                    typeStr = "댓글";
                    idStr = report.CommentId.Value.ToString();
                    var comment = await SupabaseClass.Instance.GetCommentAsync(report.CommentId.Value);
                    if (comment != null)
                    {
                        titleStr = $"댓글 (Post ID: {comment.PostId})";
                        contentStr = comment.Content;
                        dateStr = comment.Date.ToString("yyyy-MM-dd HH:mm");

                        string authorId = comment.Author;
                        if (!string.IsNullOrEmpty(authorId) && userMap.ContainsKey(authorId))
                            authorName = userMap[authorId];
                        else
                            authorName = authorId;
                    }
                }

                if (!string.IsNullOrEmpty(typeStr))
                {
                    ContentDetailForm detailForm = new ContentDetailForm(typeStr, idStr, titleStr, authorName, dateStr, contentStr);
                    detailForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("상세 정보를 불러오는 중 오류가 발생했습니다: " + ex.Message);
            }
        }

        private async void LoadDataAsync()
        {
            try
            {
                // Ensure Supabase is initialized
                await SupabaseClass.Instance.InitializeAsync();

                // Load User Map for ID -> Name conversion
                userMap = await SupabaseClass.Instance.GetUserNameMapAsync();

                allReports = await SupabaseClass.Instance.GetReportsAsync();

                // Load Posts/Comments for Author mapping
                var posts = await SupabaseClass.Instance.GetPostsAsync();
                postAuthorMap = posts.ToDictionary(p => p.Id, p => p.Author);

                var comments = await SupabaseClass.Instance.GetCommentsAsync();
                commentAuthorMap = comments.ToDictionary(c => c.Id, c => c.Author);
                
                ApplyFilters();
                UpdateStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"데이터 로드 실패 상세: {ex.ToString()}");
            }
        }

        private void ApplyFilters()
        {
            var typeFilter = cboType.SelectedIndex; // 0:All, 1:Post, 2:Comment
            var statusFilter = cboStatus.SelectedItem.ToString();
            var searchText = txtSearch.Text.Trim().ToLower();

            // Filter logic
            var filtered = allReports.Where(r => {
                bool typeMatch = true;
                if (typeFilter == 1 && r.PostId == null) typeMatch = false;
                if (typeFilter == 2 && r.CommentId == null) typeMatch = false;

                bool statusMatch = statusFilter == "전체" ||
                                   (statusFilter == "처리 대기" && r.Status == "PENDING") || 
                                   (statusFilter == "처리 완료" && r.Status == "RESOLVED") ||
                                   (statusFilter == "반려됨" && r.Status == "DISMISSED");
                
                // Get mapped names for search
                string reporterName = userMap.ContainsKey(r.ReporterId ?? "") ? userMap[r.ReporterId] : r.ReporterId;
                
                // Solve Reported User Name
                string reportedUserId = null;
                if (r.PostId.HasValue && postAuthorMap.ContainsKey(r.PostId.Value)) reportedUserId = postAuthorMap[r.PostId.Value];
                else if (r.CommentId.HasValue && commentAuthorMap.ContainsKey(r.CommentId.Value)) reportedUserId = commentAuthorMap[r.CommentId.Value];

                string reportedUserName = (!string.IsNullOrEmpty(reportedUserId) && userMap.ContainsKey(reportedUserId)) 
                                          ? userMap[reportedUserId] 
                                          : (reportedUserId ?? "-");

                bool searchMatch = string.IsNullOrEmpty(searchText) || 
                                   (r.Reason != null && r.Reason.ToLower().Contains(searchText)) ||
                                   (reporterName != null && reporterName.ToLower().Contains(searchText)) ||
                                   (reportedUserName.ToLower().Contains(searchText));
                
                return typeMatch && statusMatch && searchMatch;
            }).ToList();

            PopulateListView(filtered);
        }

        private void PopulateListView(List<Report> reports)
        {
            lvReports.Items.Clear();
            foreach (var r in reports)
            {
                var item = new ListViewItem(r.Id.ToString());
                item.SubItems.Add(r.PostId.HasValue ? "게시글" : "댓글"); // Type
                item.SubItems.Add(r.PostId.HasValue ? $"Post #{r.PostId}" : $"Comment #{r.CommentId}"); // Target
                
                string reporterName = userMap.ContainsKey(r.ReporterId ?? "") ? userMap[r.ReporterId] : (r.ReporterId ?? "Unknown");
                item.SubItems.Add(reporterName); // Reporter Name

                // Reported User
                string reportedUserId = null;
                if (r.PostId.HasValue && postAuthorMap.ContainsKey(r.PostId.Value)) reportedUserId = postAuthorMap[r.PostId.Value];
                else if (r.CommentId.HasValue && commentAuthorMap.ContainsKey(r.CommentId.Value)) reportedUserId = commentAuthorMap[r.CommentId.Value];

                string reportedUserName = (!string.IsNullOrEmpty(reportedUserId) && userMap.ContainsKey(reportedUserId)) 
                                          ? userMap[reportedUserId] 
                                          : (reportedUserId ?? "-");
                
                item.SubItems.Add(reportedUserName); 

                string fullReason = r.Reason ?? "";
                string mainReason = fullReason;
                int colonIndex = fullReason.IndexOf(":");
                if (colonIndex > 0)
                {
                    mainReason = fullReason.Substring(0, colonIndex).Trim();
                }
                item.SubItems.Add(mainReason);
                item.SubItems.Add(r.CreatedAt.ToString("yyyy-MM-dd"));
                
                // Status Translation
                string statusKr = r.Status;
                if (r.Status == "PENDING") statusKr = "대기";
                else if (r.Status == "RESOLVED") statusKr = "완료";
                else if (r.Status == "DISMISSED") statusKr = "반려";
                
                item.SubItems.Add(statusKr);
                
                // Store actual object for retrieval
                item.Tag = r;

                lvReports.Items.Add(item);
            }
        }

        private void UpdateStats()
        {
            lblTotal.Text = allReports.Count.ToString();
            lblPending.Text = allReports.Count(r => r.Status == "PENDING").ToString();
            lblResolved.Text = allReports.Count(r => r.Status == "RESOLVED").ToString();
            lblDismissed.Text = allReports.Count(r => r.Status == "DISMISSED").ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cboType.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            txtSearch.Text = "";
            ApplyFilters();
        }

        private void lvReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvReports.SelectedItems.Count > 0)
            {
                var item = lvReports.SelectedItems[0];
                var report = item.Tag as Report;
                
                if (report != null)
                {
                    // Split Reason and Detail
                    string fullReason = report.Reason ?? "";
                    string mainReason = fullReason;
                    string detailReason = "";

                    int colonIndex = fullReason.IndexOf(":");
                    if (colonIndex > 0)
                    {
                        mainReason = fullReason.Substring(0, colonIndex).Trim();
                        detailReason = fullReason.Substring(colonIndex + 1).Trim();
                    }

                    txtTargetTitle.Text = item.SubItems[2].Text; // From List View
                    txtReason.Text = mainReason;
                    txtReporter.Text = item.SubItems[3].Text; // Mapped Name
                    txtReportedUser.Text = item.SubItems[4].Text; // Mapped Name (if available)
                    
                    // Populate Detail Content
                    txtContent.Text = detailReason;
                    
                    bool isPending = report.Status == "PENDING";
                    btnResolve.Enabled = isPending;
                    btnDismiss.Enabled = isPending;
                    btnDeleteContent.Enabled = isPending; // Enable Delete Content
                }
            }
            else
            {
                ClearDetails();
            }
        }

        private void ClearDetails()
        {
            txtTargetTitle.Text = "";
            txtReason.Text = "";
            txtReporter.Text = "";
            txtReportedUser.Text = "";
            txtContent.Text = "";
            btnResolve.Enabled = false;
            btnDismiss.Enabled = false;
            btnDeleteContent.Enabled = false;
        }

        private async void btnResolve_Click(object sender, EventArgs e)
        {
            if (lvReports.SelectedItems.Count == 0) return;
            var report = lvReports.SelectedItems[0].Tag as Report;
            if (report == null) return;
            
            // 1. Find Reported User
            string reportedUserId = await SupabaseClass.Instance.GetReportedUserIdAsync(report);

            // 2. Increment Report Count
            if (!string.IsNullOrEmpty(reportedUserId))
            {
                await SupabaseClass.Instance.IncrementUserReportCountAsync(reportedUserId);
            }

            // 3. Update Report Status
            await SupabaseClass.Instance.UpdateReportStatusAsync(report.Id, "RESOLVED");
            MessageBox.Show("신고가 처리 완료되었습니다. (해당 유저 신고 횟수 +1)");
            LoadDataAsync(); // Refresh
        }

        private async void btnDismiss_Click(object sender, EventArgs e)
        {
            if (lvReports.SelectedItems.Count == 0) return;
            var report = lvReports.SelectedItems[0].Tag as Report;
            if (report == null) return;

            await SupabaseClass.Instance.UpdateReportStatusAsync(report.Id, "DISMISSED");
            MessageBox.Show("신고가 반려되었습니다.");
            LoadDataAsync(); // Refresh
        }


        private async void btnDeleteContent_Click(object sender, EventArgs e)
        {
            if (lvReports.SelectedItems.Count == 0) return;
            var report = lvReports.SelectedItems[0].Tag as Report;
            if (report == null) return;

            DialogResult result = MessageBox.Show("해당 콘텐츠를 삭제하시겠습니까?\n(삭제 후 신고는 '처리 완료' 상태로 변경됩니다)", "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (report.PostId.HasValue)
                    {
                        await SupabaseClass.Instance.DeletePostAsync(report.PostId.Value);
                    }
                    else if (report.CommentId.HasValue)
                    {
                        await SupabaseClass.Instance.DeleteCommentAsync(report.CommentId.Value);
                    }

                    // Also resolve the report
                    await SupabaseClass.Instance.UpdateReportStatusAsync(report.Id, "RESOLVED");
                    
                    MessageBox.Show("콘텐츠가 삭제되고 신고가 처리되었습니다.");
                    LoadDataAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("삭제 중 오류 발생: " + ex.Message);
                }
            }
        }
    }
}
