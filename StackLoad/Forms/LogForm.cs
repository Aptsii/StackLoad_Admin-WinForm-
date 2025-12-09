using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StackLoad.Forms
{
    public partial class LogForm : Form
    {
        private DBClass db;

        public LogForm()
        {
            InitializeComponent();
            db = new DBClass();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // 1. 전체 통계 로드
                LoadStats();
                
                // 2. 최근 활동 로드
                LoadRecentActivity();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"데이터 로드 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStats()
        {
            // 유저 수
            db.DB_Open("select count(*) as cnt from users", "users_cnt");
            if (db.ResultTable.Rows.Count > 0)
                lblTotalUsers.Text = db.ResultTable.Rows[0]["cnt"].ToString();

            // 게시글 수
            db.DB_Open("select count(*) as cnt from posts", "posts_cnt");
            if (db.ResultTable.Rows.Count > 0)
                lblTotalPosts.Text = db.ResultTable.Rows[0]["cnt"].ToString();

            // 기술 스택 수
            db.DB_Open("select count(*) as cnt from techs", "techs_cnt");
            if (db.ResultTable.Rows.Count > 0)
                lblTotalTechs.Text = db.ResultTable.Rows[0]["cnt"].ToString();
        }

        private void LoadRecentActivity()
        {
            activityListView.Items.Clear();

            // 최근 가입 유저 (최근 30명)
            db.DB_Open("select name, created_at from (select name, created_at from users order by created_at desc) where rownum <= 30", "recent_users");
            foreach (DataRow row in db.ResultTable.Rows)
            {
                ListViewItem item = new ListViewItem("신규 가입");
                item.SubItems.Add($"{row["name"]}님이 가입하셨습니다.");
                item.SubItems.Add(Convert.ToDateTime(row["created_at"]).ToString("yyyy-MM-dd HH:mm"));
                item.BackColor = Color.AliceBlue; // 유저 관련 색상
                activityListView.Items.Add(item);
            }

            // 최근 게시글 (최근 30개)
            db.DB_Open("select title, created_at from (select title, created_at from posts order by created_at desc) where rownum <= 30", "recent_posts");
            foreach (DataRow row in db.ResultTable.Rows)
            {
                ListViewItem item = new ListViewItem("새 게시글");
                item.SubItems.Add($"새 글 등록: {row["title"]}");
                item.SubItems.Add(Convert.ToDateTime(row["created_at"]).ToString("yyyy-MM-dd HH:mm"));
                item.BackColor = Color.MintCream; // 게시글 관련 색상
                activityListView.Items.Add(item);
            }

            // 최근 등록 기술 (최근 30개)
            db.DB_Open("select name, category from (select name, category from techs order by id desc) where rownum <= 30", "recent_techs");
            foreach (DataRow row in db.ResultTable.Rows)
            {
                ListViewItem item = new ListViewItem("신규 기술");
                item.SubItems.Add($"새 기술 등록: {row["name"]} ({row["category"]})");
                item.SubItems.Add("-"); // 날짜 정보 없음
                item.BackColor = Color.Lavender; // 기술 관련 색상
                activityListView.Items.Add(item);
            }
        }
    }
}
