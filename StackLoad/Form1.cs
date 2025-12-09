using StackLoad.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StackLoad
{
    /// <summary>
    /// 메인 폼 - 메뉴를 통한 폼 전환 기능 제공
    /// </summary>
    public partial class Form1 : Form
    {
        private Panel contentPanel;

        public Form1()
        {
            InitializeComponent();
            InitializeContentPanel();
            ShowUserManagementForm(); // 기본 표시
        }

        /// <summary>
        /// 콘텐츠 패널 초기화
        /// </summary>
        private void InitializeContentPanel()
        {
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(contentPanel);
            // MenuStrip이 맨 위에 표시되도록 설정
            this.menuStrip1.BringToFront();
        }

        /// <summary>
        /// 유저 관리 폼 표시
        /// </summary>
        private void ShowUserManagementForm()
        {
            contentPanel.Controls.Clear();
            UserManagementForm form = new UserManagementForm
            {
                TopLevel = false,
                Dock = DockStyle.Fill,
                FormBorderStyle = FormBorderStyle.None
            };
            contentPanel.Controls.Add(form);
            form.Show();
        }

        /// <summary>
        /// 커뮤니티 관리 폼 표시
        /// </summary>
        private void ShowCommunityManagementForm()
        {
            contentPanel.Controls.Clear();
            CommunityManagementForm form = new CommunityManagementForm
            {
                TopLevel = false,
                Dock = DockStyle.Fill,
                FormBorderStyle = FormBorderStyle.None
            };
            contentPanel.Controls.Add(form);
            form.Show();
        }

        /// <summary>
        /// 기술 스택 관리 폼 표시
        /// </summary>
        private void ShowTechStackManagementForm()
        {
            contentPanel.Controls.Clear();
            TechStackManagementForm form = new TechStackManagementForm
            {
                TopLevel = false,
                Dock = DockStyle.Fill,
                FormBorderStyle = FormBorderStyle.None
            };
            contentPanel.Controls.Add(form);
            form.Show();
        }

        // 메뉴 이벤트 핸들러
        private void menuUserManagement_Click(object sender, EventArgs e)
        {
            ShowUserManagementForm();
        }

        private void menuCommunity_Click(object sender, EventArgs e)
        {
            ShowCommunityManagementForm();
        }

        private void menuTechStack_Click(object sender, EventArgs e)
        {
            ShowTechStackManagementForm();
        }

        private async void menuDataSync_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Supabase 데이터를 로컬 DB(Oracle)와 동기화하시겠습니까?\n(유저, 커뮤니티, 기술 스택 데이터가 덮어씌워집니다)", "동기화 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                Cursor.Current = Cursors.WaitCursor;
                
                // 1. Supabase 초기화 및 데이터 가져오기
                await SupabaseClass.Instance.InitializeAsync();
                
                // 유저 데이터
                List<StackLoad.Models.User> supabaseUsers = await SupabaseClass.Instance.GetUsersAsync();
                // 게시글 데이터
                List<StackLoad.Models.Post> supabasePosts = await SupabaseClass.Instance.GetPostsAsync();
                // 기술 스택 데이터
                List<StackLoad.Models.TechStack> supabaseTechs = await SupabaseClass.Instance.GetTechStacksAsync();

                if (supabaseUsers == null) supabaseUsers = new List<StackLoad.Models.User>();
                if (supabasePosts == null) supabasePosts = new List<StackLoad.Models.Post>();
                if (supabaseTechs == null) supabaseTechs = new List<StackLoad.Models.TechStack>();

                // 2. Oracle DB 연결 및 초기화 (삭제 순서 중요: 자식 -> 부모)
                DBClass db = new DBClass();
                
                // 먼저 모든 테이블의 데이터를 삭제합니다.
                db.ExecuteNonQuery("DELETE FROM posts"); // 자식 테이블 먼저 삭제
                db.ExecuteNonQuery("DELETE FROM users"); // 부모 테이블 삭제
                db.ExecuteNonQuery("DELETE FROM techs");

                // --- 유저 데이터 삽입 ---
                db.DB_Open("select id, name, email, user_level, created_at, posts_count from users", "users");
                foreach (var user in supabaseUsers)
                {
                    DataRow newRow = db.ResultTable.NewRow();
                    newRow["id"] = user.Id;
                    newRow["name"] = user.Name ?? "Unknown";
                    newRow["email"] = user.Email ?? "";
                    newRow["user_level"] = user.Role ?? "일반"; 
                    newRow["created_at"] = user.JoinDate;
                    newRow["posts_count"] = user.Posts;
                    db.ResultTable.Rows.Add(newRow);
                }
                db.DBAdapter.Update(db.DS, "users");
                db.DS.AcceptChanges();

                // --- 게시글 데이터 삽입 ---
                db.DB_Open("select id, title, author_id, post_type, created_at, views_count, comments_count from posts", "posts");
                foreach (var post in supabasePosts)
                {
                    DataRow newRow = db.ResultTable.NewRow();
                    newRow["id"] = post.Id;
                    newRow["title"] = post.Title ?? "";
                    newRow["author_id"] = post.Author ?? "";
                    newRow["post_type"] = post.Category ?? "자유";
                    newRow["created_at"] = post.Date;
                    newRow["views_count"] = post.Views;
                    newRow["comments_count"] = post.Comments;
                    db.ResultTable.Rows.Add(newRow);
                }
                db.DBAdapter.Update(db.DS, "posts");
                db.DS.AcceptChanges();

                // --- 기술 스택 데이터 삽입 ---
                db.DB_Open("select id, name, category, description, popularity from techs", "techs");
                foreach (var tech in supabaseTechs)
                {
                    DataRow newRow = db.ResultTable.NewRow();
                    newRow["id"] = tech.Id;
                    newRow["name"] = tech.Name ?? "";
                    newRow["category"] = tech.Category ?? "";
                    newRow["description"] = tech.Description ?? "";
                    newRow["popularity"] = tech.UserCount;
                    db.ResultTable.Rows.Add(newRow);
                }
                db.DBAdapter.Update(db.DS, "techs");
                db.DS.AcceptChanges();

                MessageBox.Show($"동기화 완료!\n유저: {supabaseUsers.Count}명\n게시글: {supabasePosts.Count}개\n기술 스택: {supabaseTechs.Count}개\n\n현재 열려있는 폼을 새로고침하려면 폼을 닫고 다시 열어주세요.", "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // 현재 열려있는 폼 새로고침 (간단히 다시 로드)
                if (contentPanel.Controls.Count > 0)
                {
                    if (contentPanel.Controls[0] is UserManagementForm) ShowUserManagementForm();
                    else if (contentPanel.Controls[0] is CommunityManagementForm) ShowCommunityManagementForm();
                    else if (contentPanel.Controls[0] is TechStackManagementForm) ShowTechStackManagementForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"동기화 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuLog_Click(object sender, EventArgs e)
        {
            ShowLogForm();
        }

        private void ShowLogForm()
        {
            contentPanel.Controls.Clear();
            LogForm form = new LogForm
            {
                TopLevel = false,
                Dock = DockStyle.Fill,
                FormBorderStyle = FormBorderStyle.None
            };
            contentPanel.Controls.Add(form);
            form.Show();
        }

        private void menuStats_Click(object sender, EventArgs e)
        {
            ShowStatsForm();
        }

        private void menuReport_Click(object sender, EventArgs e)
        {
            ShowReportForm();
        }

        private void ShowReportForm()
        {
            contentPanel.Controls.Clear();
            ReportForm form = new ReportForm
            {
                TopLevel = false,
                Dock = DockStyle.Fill,
                FormBorderStyle = FormBorderStyle.None
            };
            contentPanel.Controls.Add(form);
            form.Show();
        }

        private void ShowStatsForm()
        {
            contentPanel.Controls.Clear();
            StatsForm form = new StatsForm
            {
                TopLevel = false,
                Dock = DockStyle.Fill,
                FormBorderStyle = FormBorderStyle.None
            };
            contentPanel.Controls.Add(form);
            form.Show();
        }
    }
}
