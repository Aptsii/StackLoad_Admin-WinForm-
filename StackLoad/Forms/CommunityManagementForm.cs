using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using StackLoad.Models;
using System.Threading.Tasks;

namespace StackLoad.Forms
{
    /// <summary>
    /// 커뮤니티 관리 폼
    /// </summary>
    public partial class CommunityManagementForm : Form
    {
        // Store loaded posts locally for filtering
        private List<Post> _allPosts = new List<Post>();
        
        // 수정하거나 삭제하기 위해 선택된 행의 인덱스를 저장한다. (DB PK)
        private int SelectedPostId = -1;

        public CommunityManagementForm()
        {
            InitializeComponent();

            
            // Populate Category ComboBoxes
            string[] categories = new string[] { "project", "study", "mentoring" };
            
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("전체");
            cmbFilterCategory.Items.AddRange(categories);
            cmbFilterCategory.SelectedIndex = 0; // "전체"

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(categories);

            LoadPostData();
        }

        // 유저 이름 매핑 저장
        Dictionary<string, string> userMap = new Dictionary<string, string>();

        /// <summary>
        /// 게시글 데이터 로드 (Supabase에서 가져오기)
        /// </summary>
        private async void LoadPostData()
        {
            try
            {
                // 유저 매핑 먼저 로드
                userMap = await SupabaseClass.Instance.GetUserNameMapAsync();

                var client = SupabaseClass.Instance.Client;
                var response = await client.From<Post>().Get();
                _allPosts = response.Models;

                RefreshListView(_allPosts);
                UpdateCommunityStats(_allPosts);
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터 로드 중 오류 발생: " + ex.Message);
            }
        }

        /// <summary>
        /// ListView 갱신
        /// </summary>
        private void RefreshListView(List<Post> posts)
        {
            communityListView.Items.Clear();
            foreach (var post in posts)
            {
                ListViewItem item = new ListViewItem(post.Id.ToString());
                item.SubItems.Add(post.Title ?? "");
                
                // UUID -> Name 변환
                string authorName = post.Author;
                if (!string.IsNullOrEmpty(post.Author) && userMap.ContainsKey(post.Author))
                {
                    authorName = userMap[post.Author];
                }
                item.SubItems.Add(authorName ?? "");
                
                item.SubItems.Add(post.Category ?? "");
                item.SubItems.Add(post.Date.ToString("yyyy-MM-dd"));
                item.SubItems.Add(post.Views.ToString());
                item.SubItems.Add(post.Views.ToString());
                item.SubItems.Add(post.Comments.ToString());
                item.Tag = post; // Store Post object for retrieval
                communityListView.Items.Add(item);
            }
            
            // Add DoubleClick event if not added
            communityListView.DoubleClick -= CommunityListView_DoubleClick;
            communityListView.DoubleClick += CommunityListView_DoubleClick;
            
            lblPostListCount.Text = $"게시글 목록          총 {posts.Count}건";
        }

        private void CommunityListView_DoubleClick(object sender, EventArgs e)
        {
            if (communityListView.SelectedItems.Count == 0) return;
            var post = communityListView.SelectedItems[0].Tag as Post;
            if (post == null) return;

            // Author Name
            string authorName = post.Author;
            if (!string.IsNullOrEmpty(post.Author) && userMap.ContainsKey(post.Author))
            {
                authorName = userMap[post.Author];
            }

            ContentDetailForm detailForm = new ContentDetailForm(
                "게시글",
                post.Id.ToString(),
                post.Title,
                authorName,
                post.Date.ToString("yyyy-MM-dd HH:mm"),
                post.Content
            );
            detailForm.ShowDialog();
        }

        /// <summary>
        /// 커뮤니티 통계 업데이트
        /// </summary>
        private void UpdateCommunityStats(List<Post> posts)
        {
            if (posts == null) return;

            lblTotalPosts.Text = posts.Count.ToString();
            
            long sumViews = posts.Sum(p => (long)p.Views);
            lblTotalViews.Text = sumViews.ToString();

            long sumComments = posts.Sum(p => (long)p.Comments);
            lblTotalComments.Text = sumComments.ToString();
        }

        /// <summary>
        /// ListView 행 선택 시 상세 정보 표시
        /// </summary>
        private void communityListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (communityListView.SelectedItems.Count > 0)
            {
                ListViewItem item = communityListView.SelectedItems[0];
                try
                {
                    txtId.Text = item.SubItems[0].Text;
                    txtTitle.Text = item.SubItems[1].Text;
                    txtAuthor.Text = item.SubItems[2].Text;
                    
                    string category = item.SubItems[3].Text;
                    if (cmbCategory.Items.Contains(category))
                        cmbCategory.SelectedItem = category;
                    else
                        cmbCategory.Text = category;
                        
                    if (int.TryParse(item.SubItems[0].Text, out int id))
                    {
                        SelectedPostId = id;
                    }
                }
                catch (Exception)
                {
                    // 초기 로딩 등 예외 무시
                }
            }
        }

        /// <summary>
        /// 검색 버튼 클릭
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchTitle.Text.Trim().ToLower();
            string selectedCategory = cmbFilterCategory.SelectedItem?.ToString();

            var filteredPosts = _allPosts.Where(p => 
            {
                bool categoryMatch = (selectedCategory == "전체" || selectedCategory == null) || (p.Category == selectedCategory);
                bool titleMatch = string.IsNullOrEmpty(searchText) || (p.Title != null && p.Title.ToLower().Contains(searchText));
                return categoryMatch && titleMatch;
            }).ToList();

            RefreshListView(filteredPosts);
        }

        /// <summary>
        /// 초기화 버튼 클릭
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchTitle.Text = "";
            cmbFilterCategory.SelectedIndex = 0;
            RefreshListView(_allPosts);
            UpdateCommunityStats(_allPosts);
        }

        /// <summary>
        /// 수정 버튼 클릭
        /// </summary>
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text) || SelectedPostId == -1)
                {
                    MessageBox.Show("수정할 게시글을 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var postToUpdate = _allPosts.FirstOrDefault(p => p.Id == SelectedPostId);
                if (postToUpdate != null)
                {
                    postToUpdate.Title = txtTitle.Text;
                    postToUpdate.Category = cmbCategory.SelectedItem != null ? cmbCategory.SelectedItem.ToString() : postToUpdate.Category;
                    // Author update is skipped as per original logic

                    var client = SupabaseClass.Instance.Client;
                    await client.From<Post>().Update(postToUpdate);

                    MessageBox.Show("게시글 정보가 수정되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPostData(); // Reload from server
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("수정 중 오류 발생: " + ex.Message);
            }
        }

        /// <summary>
        /// 삭제 버튼 클릭
        /// </summary>
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text) || SelectedPostId == -1)
                {
                    MessageBox.Show("삭제할 게시글을 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("선택한 게시글을 삭제하시겠습니까?", "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    var postToDelete = _allPosts.FirstOrDefault(p => p.Id == SelectedPostId);
                    if (postToDelete != null)
                    {
                        var client = SupabaseClass.Instance.Client;
                        await client.From<Post>().Delete(postToDelete);

                        MessageBox.Show("게시글이 삭제되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearDetailForm();
                        LoadPostData(); // Reload from server
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("삭제 중 오류 발생: " + ex.Message);
            }
        }

        /// <summary>
        /// 숨김 버튼 클릭
        /// </summary>
        private void btnHide_Click(object sender, EventArgs e)
        {
            MessageBox.Show("숨김 기능은 준비 중입니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// 상세 정보 폼 클리어
        /// </summary>
        private void ClearDetailForm()
        {
            txtId.Text = "";
            txtTitle.Text = "";
            txtAuthor.Text = "";
            cmbCategory.SelectedIndex = -1;
            SelectedPostId = -1;
        }
    }
}
