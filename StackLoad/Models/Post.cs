using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace StackLoad.Models
{
    /// <summary>
    /// 커뮤니티 게시글 데이터 모델
    /// </summary>
    [Table("posts")]
    public class Post : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; }

        [Column("description")]
        public string Content { get; set; }

        // In Supabase schema, author_id is a UUID string referencing auth.users or public.users
        [Column("author_id")]
        public string Author { get; set; }

        [Column("type")]
        public string Category { get; set; }

        [Column("created_at")]
        public DateTime Date { get; set; }

        [Column("views_count")]
        public int Views { get; set; }

        [Column("comments_count")]
        public int Comments { get; set; }
    }
}
