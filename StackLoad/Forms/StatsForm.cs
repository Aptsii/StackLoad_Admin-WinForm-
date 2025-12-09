using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using StackLoad;
using StackLoad.Models;

namespace StackLoad.Forms
{
    public partial class StatsForm : Form
    {
        public StatsForm()
        {
            InitializeComponent();
            InitializeControls();
        }

        private void InitializeControls()
        {
            cboStatType.SelectedIndex = 0; // Daily
            cboDataType.SelectedIndex = 0; // Users
            // cboChartType.SelectedIndex = 0; // Bar
            //cboChartType.Visible = false;

            dtpStart.Value = DateTime.Now.AddDays(-30);
            dtpEnd.Value = DateTime.Now;

            btnSearch.Click += BtnSearch_Click;
            
            // Initial Load
            LoadData();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                string statType = cboStatType.SelectedItem.ToString();
                DateTime startDate = dtpStart.Value.Date;
                DateTime endDate = dtpEnd.Value.Date.AddDays(1).AddSeconds(-1);

                string dataType = cboDataType.SelectedItem != null ? cboDataType.SelectedItem.ToString() : "유저";

                // Fetch Data from Oracle DB
                DataTable dt = FetchData(statType, dataType, startDate, endDate);

                // Update Chart
                UpdateChart(dt);

                // Update Grid
                UpdateGrid(dt);

                // Update Summary (Fetch all totals regardless of selected dataType)
                int totalUsers = GetTotalCount("users", startDate, endDate);
                int totalPosts = GetTotalCount("posts", startDate, endDate);
                int totalTechs = GetTotalCount("techs", startDate, endDate);
                
                UpdateSummary(dt, totalUsers, totalPosts, totalTechs, statType, startDate, endDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"데이터 로드 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetTotalCount(string tableName, DateTime start, DateTime end)
        {
            try
            {
                DBClass db = new DBClass();
                string startStr = start.ToString("yyyy-MM-dd HH:mm:ss");
                string endStr = end.ToString("yyyy-MM-dd HH:mm:ss");
                string query = $"SELECT COUNT(*) as Count FROM {tableName} WHERE created_at >= TO_DATE('{startStr}', 'YYYY-MM-DD HH24:MI:SS') AND created_at <= TO_DATE('{endStr}', 'YYYY-MM-DD HH24:MI:SS')";
                
                db.DB_Open(query, $"{tableName}_count");
                if (db.DS.Tables[$"{tableName}_count"].Rows.Count > 0)
                {
                    return Convert.ToInt32(db.DS.Tables[$"{tableName}_count"].Rows[0]["Count"]);
                }
                return 0;
            }
            catch
            {
                return 0; // Table might not exist or other error
            }
        }

        private DataTable FetchData(string statType, string dataType, DateTime start, DateTime end)
        {
            DBClass db = new DBClass();
            DataTable result = new DataTable();
            result.Columns.Add("Period", typeof(string));

            string dateFormat = "";
            string groupBy = "";

            if (statType == "일별 통계")
            {
                dateFormat = "YYYY-MM-DD";
                groupBy = "TO_CHAR(created_at, 'YYYY-MM-DD')";
            }
            else if (statType == "월별 통계")
            {
                dateFormat = "YYYY-MM";
                groupBy = "TO_CHAR(created_at, 'YYYY-MM')";
            }
            else // 연도별
            {
                dateFormat = "YYYY";
                groupBy = "TO_CHAR(created_at, 'YYYY')";
            }

            string startStr = start.ToString("yyyy-MM-dd HH:mm:ss");
            string endStr = end.ToString("yyyy-MM-dd HH:mm:ss");

            if (dataType == "유저")
            {
                result.Columns.Add("Users", typeof(int));
                string query = $"SELECT {groupBy} as Period, COUNT(*) as Count FROM users WHERE created_at >= TO_DATE('{startStr}', 'YYYY-MM-DD HH24:MI:SS') AND created_at <= TO_DATE('{endStr}', 'YYYY-MM-DD HH24:MI:SS') GROUP BY {groupBy} ORDER BY Period";
                
                db.DB_Open(query, "users_stat");
                DataTable dt = db.DS.Tables["users_stat"];

                foreach (DataRow dr in dt.Rows)
                {
                    DataRow row = result.NewRow();
                    row["Period"] = dr["Period"];
                    row["Users"] = Convert.ToInt32(dr["Count"]);
                    result.Rows.Add(row);
                }
            }
            else if (dataType == "커뮤니티")
            {
                // Group by Period AND Type
                // "type" caused ORA-00904, so it must be "post_type" (based on legacy schema)
                string query = $"SELECT {groupBy} as Period, post_type, COUNT(*) as Count FROM posts WHERE created_at >= TO_DATE('{startStr}', 'YYYY-MM-DD HH24:MI:SS') AND created_at <= TO_DATE('{endStr}', 'YYYY-MM-DD HH24:MI:SS') GROUP BY {groupBy}, post_type ORDER BY Period";
                
                db.DB_Open(query, "posts_stat");
                DataTable dt = db.DS.Tables["posts_stat"];

                // Pivot Data
                // 1. Get all unique types to create columns
                var types = dt.AsEnumerable().Select(r => r["post_type"].ToString()).Distinct().OrderBy(t => t).ToList();
                foreach (var type in types)
                {
                    if (!result.Columns.Contains(type))
                        result.Columns.Add(type, typeof(int));
                }

                // 2. Group by Period and populate rows
                var periods = dt.AsEnumerable().Select(r => r["Period"].ToString()).Distinct().OrderBy(p => p).ToList();
                foreach (var period in periods)
                {
                    DataRow row = result.NewRow();
                    row["Period"] = period;
                    
                    foreach (var type in types)
                    {
                        var match = dt.AsEnumerable().FirstOrDefault(r => r["Period"].ToString() == period && r["post_type"].ToString() == type);
                        row[type] = match != null ? Convert.ToInt32(match["Count"]) : 0;
                    }
                    result.Rows.Add(row);
                }
            }
            else if (dataType == "기술")
            {
                // Group by Period AND Category
                // Note: 'category' column in techs table
                string query = $"SELECT {groupBy} as Period, category, COUNT(*) as Count FROM techs WHERE created_at >= TO_DATE('{startStr}', 'YYYY-MM-DD HH24:MI:SS') AND created_at <= TO_DATE('{endStr}', 'YYYY-MM-DD HH24:MI:SS') GROUP BY {groupBy}, category ORDER BY Period";
                
                try 
                {
                    db.DB_Open(query, "techs_stat");
                    DataTable dt = db.DS.Tables["techs_stat"];

                    // Pivot Data
                    var categories = dt.AsEnumerable().Select(r => r["category"].ToString()).Distinct().OrderBy(c => c).ToList();
                    foreach (var cat in categories)
                    {
                        if (!result.Columns.Contains(cat))
                            result.Columns.Add(cat, typeof(int));
                    }

                    var periods = dt.AsEnumerable().Select(r => r["Period"].ToString()).Distinct().OrderBy(p => p).ToList();
                    foreach (var period in periods)
                    {
                        DataRow row = result.NewRow();
                        row["Period"] = period;
                        
                        foreach (var cat in categories)
                        {
                            var match = dt.AsEnumerable().FirstOrDefault(r => r["Period"].ToString() == period && r["category"].ToString() == cat);
                            row[cat] = match != null ? Convert.ToInt32(match["Count"]) : 0;
                        }
                        result.Rows.Add(row);
                    }
                }
                catch
                {
                    // Fallback if query fails (e.g. column missing)
                }
            }

            return result;
        }

        private void UpdateChart(DataTable dt)
        {
            chartStats.Series.Clear();
            SeriesChartType type = SeriesChartType.Column; // Changed from StackedColumn to Column for better comparison

            // Custom Palette
            Color[] palette = new Color[] {
                Color.FromArgb(74, 118, 168), // Blue
                Color.FromArgb(231, 76, 60),  // Red
                Color.FromArgb(46, 204, 113), // Green
                Color.FromArgb(241, 196, 15), // Yellow
                Color.FromArgb(155, 89, 182), // Purple
                Color.FromArgb(52, 73, 94),   // Dark Blue
                Color.FromArgb(22, 160, 133), // Teal
                Color.FromArgb(211, 84, 0)    // Orange
            };
            int colorIndex = 0;

            // Dynamically create series from DataTable columns (excluding "Period")
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "Period") continue;

                Series series = new Series(col.ColumnName);
                series.ChartType = type;
                series.Color = palette[colorIndex % palette.Length];
                colorIndex++;
                
                foreach (DataRow row in dt.Rows)
                {
                    series.Points.AddXY(row["Period"].ToString(), Convert.ToInt32(row[col.ColumnName]));
                }
                
                chartStats.Series.Add(series);
            }
        }

        private void UpdateGrid(DataTable dt)
        {
            // Add Total Column for display if not exists (sum of all numeric columns)
            if (!dt.Columns.Contains("Total"))
            {
                dt.Columns.Add("Total", typeof(int));
                foreach (DataRow row in dt.Rows)
                {
                    int sum = 0;
                    foreach (DataColumn col in dt.Columns)
                    {
                        if (col.ColumnName == "Period" || col.ColumnName == "Total") continue;
                        sum += Convert.ToInt32(row[col.ColumnName]);
                    }
                    row["Total"] = sum;
                }
            }

            dgvStats.DataSource = dt;
            
            // Auto-size columns
            foreach (DataGridViewColumn col in dgvStats.Columns)
            {
                col.HeaderText = col.Name; // Use column name as header
            }
            dgvStats.Columns["Period"].HeaderText = "기간";
            dgvStats.Columns["Total"].HeaderText = "합계";
        }

        private void UpdateSummary(DataTable dt, int totalUsers, int totalPosts, int totalTechs, string statType, DateTime start, DateTime end)
        {
            // Calculate Period Count
            int periodCount = 1;
            if (statType == "일별 통계")
                periodCount = (int)(end - start).TotalDays + 1;
            else if (statType == "월별 통계")
                periodCount = ((end.Year - start.Year) * 12) + end.Month - start.Month + 1;
            else // 연도별
                periodCount = end.Year - start.Year + 1;

            if (periodCount < 1) periodCount = 1;

            // Update Labels
            lblTotalUsers.Text = totalUsers.ToString("N0");
            lblAvgUsers.Text = (totalUsers / periodCount).ToString("N0");

            lblTotalPosts.Text = totalPosts.ToString("N0");
            lblAvgPosts.Text = (totalPosts / periodCount).ToString("N0");

            lblTotalTech.Text = totalTechs.ToString("N0");
            lblAvgTech.Text = (totalTechs / periodCount).ToString("N0");

            // Generate Analysis (using the specific dt for the selected type)
            string dataType = cboDataType.SelectedItem != null ? cboDataType.SelectedItem.ToString() : "유저";
            int selectedTotal = 0;
            if (dataType == "유저") selectedTotal = totalUsers;
            else if (dataType == "커뮤니티") selectedTotal = totalPosts;
            else if (dataType == "기술") selectedTotal = totalTechs;

            GenerateAnalysis(dt, dataType, selectedTotal);
        }

        private void GenerateAnalysis(DataTable dt, string dataType, int total)
        {
            if (dt.Rows.Count == 0)
            {
                txtAnalysis.Text = "데이터가 없습니다.";
                return;
            }

            string analysis = $"[ {dataType} 통계 분석 ]\r\n\r\n";
            analysis += $"총 합계: {total:N0}\r\n";
            analysis += $"기간: {dt.Rows[0]["Period"]} ~ {dt.Rows[dt.Rows.Count - 1]["Period"]}\r\n\r\n";

            // 1. Trend Analysis (Simple: Start vs End)
            int startVal = Convert.ToInt32(dt.Rows[0]["Total"]);
            int endVal = Convert.ToInt32(dt.Rows[dt.Rows.Count - 1]["Total"]);
            
            if (endVal > startVal)
                analysis += "▶ 전반적으로 증가하는 추세입니다.\r\n";
            else if (endVal < startVal)
                analysis += "▶ 전반적으로 감소하는 추세입니다.\r\n";
            else
                analysis += "▶ 큰 변동 없이 유지되고 있습니다.\r\n";

            // 2. Peak Period
            var maxRow = dt.AsEnumerable().OrderByDescending(r => r.Field<int>("Total")).First();
            analysis += $"▶ 가장 활발했던 시기: {maxRow["Period"]} ({maxRow.Field<int>("Total"):N0})\r\n";

            // 3. Category Breakdown (if applicable)
            if (dataType != "유저")
            {
                analysis += "\r\n[ 카테고리별 비중 ]\r\n";
                Dictionary<string, int> catTotals = new Dictionary<string, int>();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName == "Period" || col.ColumnName == "Total") continue;
                    int colSum = dt.AsEnumerable().Sum(r => Convert.ToInt32(r[col.ColumnName]));
                    catTotals.Add(col.ColumnName, colSum);
                }

                var sortedCats = catTotals.OrderByDescending(x => x.Value);
                foreach (var item in sortedCats)
                {
                    double percent = total > 0 ? (double)item.Value / total * 100 : 0;
                    analysis += $"- {item.Key}: {item.Value:N0} ({percent:F1}%)\r\n";
                }

                if (sortedCats.Any())
                {
                    analysis += $"\r\n▶ 가장 인기 있는 항목: {sortedCats.First().Key}";
                }
            }

            txtAnalysis.Text = analysis;
        }
    }
}
