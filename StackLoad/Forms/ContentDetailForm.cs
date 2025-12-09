using System;
using System.Windows.Forms;

namespace StackLoad.Forms
{
    public partial class ContentDetailForm : Form
    {
        public ContentDetailForm(string type, string id, string title, string author, string date, string content)
        {
            InitializeComponent();
            
            lblType.Text = type;
            lblId.Text = $"ID: {id}";
            txtTitle.Text = title;
            lblAuthor.Text = $"작성자: {author}";
            lblDate.Text = $"작성일: {date}";
            // Normalize line endings for WinForms TextBox
            txtContent.Text = content?.Replace("\r\n", "\n").Replace("\n", "\r\n");
            
            // Ensure WordWrap is on (it is default but just to be safe)
            txtContent.WordWrap = true;

            if (type == "댓글")
            {
                // 댓글인 경우 제목 칸을 비활성화하거나 안보이게 처리 등
                // 여기서는 그냥 "댓글은 제목이 없습니다" 등으로 처리되거나, 호출하는 쪽에서 title을 적절히 보냄
                if (string.IsNullOrEmpty(title)) 
                    txtTitle.Visible = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
