using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Supabase;
using StackLoad.Models;

namespace StackLoad
{
    public class SupabaseClass
    {
        private static SupabaseClass instance;
        private Client supabase;
        // TODO: Replace with your actual Supabase URL and Key
        private const string SupabaseUrl = "https://tzmljcmhoceclbiehzos.supabase.co";
        private const string SupabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InR6bWxqY21ob2NlY2xiaWVoem9zIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTgwNzY1NDYsImV4cCI6MjA3MzY1MjU0Nn0.EaaeAATDq_n2vO9rF37H65m5P9Wn3kTDMkJkBcAwWKQ";

        private SupabaseClass()
        {
            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true
            };
            supabase = new Client(SupabaseUrl, SupabaseKey, options);
        }

        public Client Client => supabase;

        public static SupabaseClass Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SupabaseClass();
                }
                return instance;
            }
        }

        public async Task InitializeAsync()
        {
            await supabase.InitializeAsync();
        }

        /// <summary>
        /// Supabase에서 모든 유저 정보 가져오기
        /// </summary>
        public async Task<List<StackLoad.Models.User>> GetUsersAsync()
        {
            var response = await supabase.From<StackLoad.Models.User>().Get();
            return response.Models;
        }

        /// <summary>
        /// Supabase에서 모든 게시글 정보 가져오기
        /// </summary>
        public async Task<List<StackLoad.Models.Post>> GetPostsAsync()
        {
            var response = await supabase.From<StackLoad.Models.Post>().Get();
            return response.Models;
        }

        /// <summary>
        /// ID로 게시글 정보 가져오기
        /// </summary>
        public async Task<StackLoad.Models.Post> GetPostAsync(int id)
        {
            var response = await supabase.From<StackLoad.Models.Post>()
                .Where(p => p.Id == id)
                .Single();
            return response;
        }

        /// <summary>
        /// ID로 댓글 정보 가져오기
        /// </summary>
        public async Task<StackLoad.Models.Comment> GetCommentAsync(int id)
        {
            var response = await supabase.From<StackLoad.Models.Comment>()
                .Where(c => c.Id == id)
                .Single();
            return response;
        }

        /// <summary>
        /// ID로 유저 이름 맵 가져오기 (Dictionary)
        /// </summary>
        public async Task<Dictionary<string, string>> GetUserNameMapAsync()
        {
            var users = await GetUsersAsync();
            var map = new Dictionary<string, string>();
            foreach (var u in users)
            {
                if (!string.IsNullOrEmpty(u.Id) && !map.ContainsKey(u.Id))
                {
                    map[u.Id] = u.Name ?? "Unknown";
                }
            }
            return map;
        }

        /// <summary>
        /// Supabase에서 모든 기술 스택 정보 가져오기
        /// </summary>
        public async Task<List<StackLoad.Models.TechStack>> GetTechStacksAsync()
        {
            var response = await supabase.From<StackLoad.Models.TechStack>().Get();
            return response.Models;
        }

        public async Task DeleteUserAsync(string userId)
        {
            await supabase.From<StackLoad.Models.User>().Where(x => x.Id == userId).Delete();
        }

        public async Task UpdateUserAsync(StackLoad.Models.User user)
        {
            await supabase.From<StackLoad.Models.User>().Update(user);
        }

        /// <summary>
        /// Supabase에서 모든 신고 정보 가져오기
        /// </summary>
        public async Task<List<StackLoad.Models.Report>> GetReportsAsync()
        {
            var response = await supabase.From<StackLoad.Models.Report>().Get();
            return response.Models;
        }

        /// <summary>
        /// 신고 상태 업데이트
        /// </summary>
        public async Task UpdateReportStatusAsync(int reportId, string status)
        {
            var response = await supabase.From<StackLoad.Models.Report>()
                .Where(r => r.Id == reportId)
                .Single();

            if (response != null)
            {
                response.Status = status;
                await supabase.From<StackLoad.Models.Report>().Update(response);
            }
        }
        /// <summary>
        /// Supabase에서 모든 댓글 정보 가져오기
        /// </summary>
        public async Task<List<StackLoad.Models.Comment>> GetCommentsAsync()
        {
            var response = await supabase.From<StackLoad.Models.Comment>().Get();
            return response.Models;
        }

        /// <summary>
        /// 유저별 신고 누적 횟수 가져오기
        /// </summary>
        public async Task<Dictionary<string, int>> GetUserReportCountsAsync()
        {
            var reports = await GetReportsAsync();
            var posts = await GetPostsAsync();
            var comments = await GetCommentsAsync();

            var reportCounts = new Dictionary<string, int>();

            // Helper maps for quick lookup
            var postAuthorMap = new Dictionary<int, string>();
            foreach (var p in posts) postAuthorMap[p.Id] = p.Author;

            var commentAuthorMap = new Dictionary<int, string>();
            foreach (var c in comments) commentAuthorMap[c.Id] = c.Author;

            foreach (var report in reports)
            {
                string reportedUserId = null;

                // Find Author of the reported content
                if (report.PostId.HasValue && postAuthorMap.ContainsKey(report.PostId.Value))
                {
                    reportedUserId = postAuthorMap[report.PostId.Value];
                }
                else if (report.CommentId.HasValue && commentAuthorMap.ContainsKey(report.CommentId.Value))
                {
                    reportedUserId = commentAuthorMap[report.CommentId.Value];
                }

                if (!string.IsNullOrEmpty(reportedUserId))
                {
                    if (!reportCounts.ContainsKey(reportedUserId))
                        reportCounts[reportedUserId] = 0;
                    
                    reportCounts[reportedUserId]++;
                }
            }

            return reportCounts;
        }


        /// <summary>
        /// 신고된 콘텐츠(게시글/댓글)의 작성자 ID를 찾습니다.
        /// </summary>
        public async Task<string> GetReportedUserIdAsync(Report report)
        {
            if (report.PostId.HasValue)
            {
                var response = await supabase.From<StackLoad.Models.Post>()
                    .Where(p => p.Id == report.PostId.Value)
                    .Single();
                return response?.Author;
            }
            else if (report.CommentId.HasValue)
            {
                var response = await supabase.From<StackLoad.Models.Comment>()
                    .Where(c => c.Id == report.CommentId.Value)
                    .Single();
                return response?.Author;
            }
            return null;
        }

        /// <summary>
        /// 유저의 신고 누적 횟수를 1 증가시킵니다.
        /// </summary>
        public async Task IncrementUserReportCountAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return;

            var userResponse = await supabase.From<StackLoad.Models.User>()
                .Where(u => u.Id == userId)
                .Single();
            
            var user = userResponse;
            if (user != null)
            {
                user.ReportCount += 1;
                await supabase.From<StackLoad.Models.User>().Update(user);
            }
        }

        /// <summary>
        /// 유저의 상태(status)를 업데이트합니다. (예: active <-> banned)
        /// </summary>
        public async Task UpdateUserStatusAsync(string userId, string newStatus)
        {
            var userResponse = await supabase.From<StackLoad.Models.User>()
                .Where(u => u.Id == userId)
                .Single();

            var user = userResponse;
            if (user != null)
            {
                user.Status = newStatus;
                await supabase.From<StackLoad.Models.User>().Update(user);
            }
        }

        /// <summary>
        /// 게시글 삭제
        /// </summary>
        public async Task DeletePostAsync(int postId)
        {
            await supabase.From<StackLoad.Models.Post>().Where(x => x.Id == postId).Delete();
        }

        /// <summary>
        /// 댓글 삭제
        /// </summary>
        public async Task DeleteCommentAsync(int commentId)
        {
            await supabase.From<StackLoad.Models.Comment>().Where(x => x.Id == commentId).Delete();
        }
    }
}
