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
    /// 기술 스택 관리 폼
    /// </summary>
    public partial class TechStackManagementForm : Form
    {
        // Store loaded tech stacks locally for filtering
        private List<TechStack> _allTechStacks = new List<TechStack>();

        // 수정하거나 삭제하기 위해 선택된 행의 인덱스를 저장한다. (DB PK)
        private int SelectedTechId = -1;

        public TechStackManagementForm()
        {
            InitializeComponent();
            cmbSearchCategory.SelectedIndex = 0; // Default to '전체'
            // DB_Open removed
            LoadTechStackData();
        }

        /// <summary>
        /// 기술 스택 데이터 로드 (Supabase에서 가져오기)
        /// </summary>
        private async void LoadTechStackData()
        {
            try
            {
                var client = SupabaseClass.Instance.Client;
                var response = await client.From<TechStack>().Get();
                _allTechStacks = response.Models;

                RefreshListView(_allTechStacks);
                UpdateTechStats(_allTechStacks);
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터 로드 중 오류 발생: " + ex.Message);
            }
        }

        private void RefreshListView(List<TechStack> techStacks)
        {
            techListView.Items.Clear();
            foreach (var tech in techStacks)
            {
                ListViewItem item = new ListViewItem(tech.Id.ToString());
                item.SubItems.Add(tech.Name ?? "");
                item.SubItems.Add(tech.Category ?? "");
                item.SubItems.Add(tech.Description ?? "");
                item.SubItems.Add(tech.UserCount.ToString());
                item.SubItems.Add(""); // Version
                techListView.Items.Add(item);
            }
            lblTechListCount.Text = $"기술 목록          총 {techStacks.Count}건";
        }

        /// <summary>
        /// 기술 통계 업데이트
        /// </summary>
        private void UpdateTechStats(List<TechStack> techStacks)
        {
            if (techStacks == null) return;

            lblTotalTechs.Text = techStacks.Count.ToString();
            lblFrontendCount.Text = techStacks.Count(t => t.Category == "Frontend").ToString();
            lblBackendCount.Text = techStacks.Count(t => t.Category == "Backend").ToString();
            
            long sumUserCount = techStacks.Sum(t => (long)t.UserCount);
            lblTotalUserCount.Text = sumUserCount.ToString();
        }

        /// <summary>
        /// ListView 행 선택 시 상세 정보 표시
        /// </summary>
        private void techListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (techListView.SelectedItems.Count > 0)
            {
                ListViewItem item = techListView.SelectedItems[0];
                try
                {
                    txtId.Text = item.SubItems[0].Text;
                    txtDetailName.Text = item.SubItems[1].Text;
                    // Version 컬럼은 DB에 없으므로 제외하거나 빈값 처리
                    txtDetailVersion.Text = ""; 
                    
                    string category = item.SubItems[2].Text;
                    if (cmbDetailCategory.Items.Contains(category))
                        cmbDetailCategory.SelectedItem = category;
                    else
                        cmbDetailCategory.Text = category;

                    txtDescription.Text = item.SubItems[3].Text;
                    
                    if (int.TryParse(item.SubItems[0].Text, out int id))
                    {
                        SelectedTechId = id;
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
            try
            {
                string nameFilter = txtSearchName.Text.Trim().ToLower();
                string categoryFilter = cmbSearchCategory.SelectedItem != null ? cmbSearchCategory.SelectedItem.ToString() : "전체";

                var filteredList = _allTechStacks.Where(t => 
                {
                    bool nameMatch = string.IsNullOrEmpty(nameFilter) || (t.Name != null && t.Name.ToLower().Contains(nameFilter));
                    bool categoryMatch = (categoryFilter == "전체") || (t.Category == categoryFilter);
                    return nameMatch && categoryMatch;
                }).ToList();

                RefreshListView(filteredList);
                lblTechListCount.Text = $"기술 목록          검색 결과 {filteredList.Count}건";
            }
            catch (Exception ex)
            {
                MessageBox.Show("검색 중 오류 발생: " + ex.Message);
            }
        }

        /// <summary>
        /// 초기화 버튼 클릭
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Text = "";
            cmbSearchCategory.SelectedIndex = 0; // 전체
            RefreshListView(_allTechStacks);
            UpdateTechStats(_allTechStacks);
        }

        /// <summary>
        /// 수정 버튼 클릭
        /// </summary>
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text) || SelectedTechId == -1)
                {
                    MessageBox.Show("수정할 기술을 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var techToUpdate = _allTechStacks.FirstOrDefault(t => t.Id == SelectedTechId);
                if (techToUpdate != null)
                {
                    techToUpdate.Name = txtDetailName.Text;
                    techToUpdate.Category = cmbDetailCategory.SelectedItem != null ? cmbDetailCategory.SelectedItem.ToString() : techToUpdate.Category;
                    techToUpdate.Description = txtDescription.Text;

                    var client = SupabaseClass.Instance.Client;
                    await client.From<TechStack>().Update(techToUpdate);

                    MessageBox.Show("기술 정보가 수정되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTechStackData(); // Reload from server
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
                if (string.IsNullOrEmpty(txtId.Text) || SelectedTechId == -1)
                {
                    MessageBox.Show("삭제할 기술을 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("선택한 기술을 삭제하시겠습니까?", "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    var techToDelete = _allTechStacks.FirstOrDefault(t => t.Id == SelectedTechId);
                    if (techToDelete != null)
                    {
                        var client = SupabaseClass.Instance.Client;
                        await client.From<TechStack>().Delete(techToDelete);

                        MessageBox.Show("기술이 삭제되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearDetailForm();
                        LoadTechStackData(); // Reload from server
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("삭제 중 오류 발생: " + ex.Message);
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
            txtDetailName.Text = "";
            txtDetailVersion.Text = "";
            cmbDetailCategory.SelectedIndex = -1;
            txtDescription.Text = "";
            SelectedTechId = -1;
        }
    }
}
