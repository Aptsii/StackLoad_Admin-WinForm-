using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using StackLoad.Models;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace StackLoad.Forms
{
    /// <summary>
    /// 유저 관리 폼
    /// </summary>
    public partial class UserManagementForm : Form
    {
        // DBClass 인스턴스
        DBClass db = new DBClass();

        // 수정하거나 삭제하기 위해 선택된 행의 인덱스를 저장한다. (DB PK)
        private string SelectedUserId;

        // Store report counts
        private Dictionary<string, int> userReportCounts = new Dictionary<string, int>();
        // Store user status
        private Dictionary<string, string> userStatusMap = new Dictionary<string, string>();

        public UserManagementForm()
        {
            InitializeComponent();
            DB_Open();
            LoadUserData();
            UpdateUserStats();
        }

        private void DB_Open()
        {
            try
            {
                string commandString = "select id, name, email, user_level, created_at, posts_count from users";
                db.DB_Open(commandString, "users");

                // PK 설정 (Find 메서드 사용을 위해)
                DataColumn[] PrimaryKey = new DataColumn[1];
                PrimaryKey[0] = db.ResultTable.Columns["id"];
                db.ResultTable.PrimaryKey = PrimaryKey;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private async void LoadUserData()
        {
            try
            {
                try 
                {
                    // Fetch Users from Supabase (contains ReportCount and Status)
                    var users = await SupabaseClass.Instance.GetUsersAsync();
                    
                    // Populate Status Map
                    userStatusMap = users.ToDictionary(u => u.Id, u => u.Status ?? "active");

                    // Populate Report Counts from User table (persisted count)
                    userReportCounts = users.ToDictionary(u => u.Id, u => u.ReportCount);
                } 
                catch (Exception ex) 
                { 
                    // Fail silently or log, don't crash full load
                    Console.WriteLine("Supabase fetch failed: " + ex.Message);
                }

                db.DBAdapter.Fill(db.DS, "users");
                db.ResultTable = db.DS.Tables["users"];
                
                RefreshListView();
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        /// <summary>
        /// ListView 갱신 (DataTable DefaultView 기준)
        /// </summary>
        private void RefreshListView()
        {
            userListView.Items.Clear();
            foreach (DataRowView rowView in db.ResultTable.DefaultView)
            {
                DataRow row = rowView.Row;
                string userId = row["id"].ToString();
                
                ListViewItem item = new ListViewItem(userId);
                item.SubItems.Add(row["name"].ToString());
                item.SubItems.Add(row["email"].ToString());
                item.SubItems.Add(row["user_level"].ToString());
                DateTime date = row["created_at"] != DBNull.Value ? Convert.ToDateTime(row["created_at"]) : DateTime.MinValue;
                item.SubItems.Add(date.ToString("yyyy-MM-dd"));
                item.SubItems.Add(row["posts_count"].ToString());
                
                // Add Report Count
                int reportCount = userReportCounts.ContainsKey(userId) ? userReportCounts[userId] : 0;
                item.SubItems.Add(reportCount.ToString());

                // Add Status
                string status = userStatusMap.ContainsKey(userId) ? userStatusMap[userId] : "active";
                item.SubItems.Add(status);

                // Color code if high reports
                if (reportCount >= 5) item.BackColor = System.Drawing.Color.MistyRose;

                userListView.Items.Add(item);
            }
        }

        /// <summary>
        /// 유저 통계 업데이트
        /// </summary>
        private void UpdateUserStats()
        {
            if (db.ResultTable == null) return;

            lblTotalUsers.Text = db.ResultTable.Rows.Count.ToString();
            
            int adminCount = db.ResultTable.Select("user_level = '관리자'").Length;
            lblAdminCount.Text = adminCount.ToString();

            int moderatorCount = db.ResultTable.Select("user_level = '운영자'").Length;
            lblModeratorCount.Text = moderatorCount.ToString();

            int normalCount = db.ResultTable.Select("user_level = '일반'").Length;
            lblNormalCount.Text = normalCount.ToString();
            
            lblUserListCount.Text = $"유저 목록          총 {db.ResultTable.Rows.Count}건";
        }

        /// <summary>
        /// ListView 행 선택 시 상세 정보 표시
        /// </summary>
        private void userListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (userListView.SelectedItems.Count > 0)
            {
                ListViewItem item = userListView.SelectedItems[0];
                try 
                {
                    txtId.Text = item.SubItems[0].Text;
                    txtName.Text = item.SubItems[1].Text;
                    txtEmail.Text = item.SubItems[2].Text;
                    
                    string role = item.SubItems[3].Text;
                    if (cmbRole.Items.Contains(role))
                        cmbRole.SelectedItem = role;
                    else
                        cmbRole.Text = role;
                        
                    SelectedUserId = item.SubItems[0].Text; 

                    // Update Ban Button Text based on Status
                    // Indices: 0:Id, 1:Name, 2:Email, 3:Role, 4:JoinDate, 5:Posts, 6:ReportCount, 7:Status
                    string status = "active";
                    if (item.SubItems.Count > 7) 
                    {
                        status = item.SubItems[7].Text;
                    }
                    
                    if (status == "banned" || status == "차단됨")
                    {
                        btnBan.Text = "차단 해제";
                        btnBan.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        btnBan.Text = "제재/차단";
                        btnBan.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception)
                {
                    // 예외 무시
                }
            }
            else
            {
                ClearDetailForm();
                btnBan.Text = "제재/차단";
                btnBan.ForeColor = System.Drawing.Color.Red;
            }
        }

        /// <summary>
        /// 검색 버튼 클릭
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                db.ResultTable.DefaultView.RowFilter = "";
            }
            if (!string.IsNullOrEmpty(searchText))
            {
                db.ResultTable.DefaultView.RowFilter = $"name LIKE '%{searchText}%' OR email LIKE '%{searchText}%'";
            }
            lblUserListCount.Text = $"유저 목록          총 {db.ResultTable.DefaultView.Count}건";
            RefreshListView(); // Refresh ListView with filtered data
        }

        /// <summary>
        /// 초기화 버튼 클릭
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            db.ResultTable.DefaultView.RowFilter = "";
            RefreshListView();
            UpdateUserStats();
        }

        /// <summary>
        /// 수정 버튼 클릭
        /// </summary>
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("수정할 유저를 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow currRow = db.ResultTable.Rows.Find(SelectedUserId);
                if (currRow != null)
                {
                    // 1. Supabase 업데이트 준비
                    var updatedUser = new StackLoad.Models.User
                    {
                        Id = SelectedUserId,
                        Name = txtName.Text,
                        Email = txtEmail.Text,
                        Role = cmbRole.SelectedItem != null ? cmbRole.SelectedItem.ToString() : currRow["user_level"].ToString(),
                        JoinDate = currRow["created_at"] != DBNull.Value ? Convert.ToDateTime(currRow["created_at"]) : DateTime.Now,
                        Posts = currRow["posts_count"] != DBNull.Value ? Convert.ToInt32(currRow["posts_count"]) : 0
                    };

                    // 2. Supabase 업데이트 시도
                    try
                    {
                        await SupabaseClass.Instance.InitializeAsync();
                        await SupabaseClass.Instance.UpdateUserAsync(updatedUser);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Supabase 업데이트 중 오류 발생: {ex.Message}\n로컬 DB만 업데이트합니다.", "경고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // 3. 로컬 DB 업데이트
                    currRow.BeginEdit();
                    currRow["name"] = updatedUser.Name;
                    currRow["email"] = updatedUser.Email;
                    currRow["user_level"] = updatedUser.Role;
                    currRow.EndEdit();

                    // DB 업데이트
                    db.DBAdapter.Update(db.DS, "users");
                    db.DS.AcceptChanges(); // 커밋된 상태로 변경
                    
                    UpdateUserStats();
                    LoadUserData(); // DB Reload and Refresh ListView
                    MessageBox.Show("유저 정보가 수정되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        /// <summary>
        /// 삭제 버튼 클릭
        /// </summary>
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("삭제할 유저를 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("선택한 유저를 삭제하시겠습니까?\n(Supabase와 Oracle DB 모두에서 삭제됩니다)", "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // 1. Supabase에서 삭제
                    try 
                    {
                        await SupabaseClass.Instance.InitializeAsync();
                        await SupabaseClass.Instance.DeleteUserAsync(SelectedUserId);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Supabase 삭제 중 오류 발생: {ex.Message}\nOracle DB 삭제를 진행합니다.", "경고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // 2. Oracle DB에서 삭제
                    DataRow currRow = db.ResultTable.Rows.Find(SelectedUserId);
                    if (currRow != null)
                    {
                        currRow.Delete();
                        
                        db.DBAdapter.Update(db.DS, "users");
                        db.DS.AcceptChanges();

                        UpdateUserStats();
                        LoadUserData(); // DB Reload and Refresh ListView
                        ClearDetailForm();
                        MessageBox.Show("유저가 삭제되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        /// <summary>
        /// 상세 정보 초기화 버튼 클릭
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDetailForm();
        }

        /// <summary>
        /// 상세 정보 폼 클리어
        /// </summary>
        private void ClearDetailForm()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            cmbRole.SelectedIndex = -1;
            SelectedUserId = "";
        }

        private async void btnBan_Click(object sender, EventArgs e)
        {
             try
            {
                if (string.IsNullOrEmpty(txtId.Text) || string.IsNullOrEmpty(SelectedUserId))
                {
                    MessageBox.Show("제재할 유저를 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string currentStatus = userStatusMap.ContainsKey(SelectedUserId) ? userStatusMap[SelectedUserId] : "active";
                bool isBanned = currentStatus == "banned";
                string nextStatus = isBanned ? "active" : "banned";
                string actionName = isBanned ? "차단 해제" : "차단";

                DialogResult result = MessageBox.Show($"'{(txtName.Text)}' 유저를 {actionName}하시겠습니까?", "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    await SupabaseClass.Instance.UpdateUserStatusAsync(SelectedUserId, nextStatus);
                    
                    // Update Local Map
                    userStatusMap[SelectedUserId] = nextStatus;
                    
                    RefreshListView(); // Refresh UI
                    MessageBox.Show($"유저가 {actionName}되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류 발생: " + ex.Message);
            }
        }
    }
}
