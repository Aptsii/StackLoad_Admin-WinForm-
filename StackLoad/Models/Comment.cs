using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace StackLoad.Models
{
    [Table("comments")]
    public class Comment : BaseModel
    {
        [PrimaryKey("id")]
        public int Id { get; set; }

        [Column("content")]
        public string Content { get; set; }

        [Column("author_id")]
        public string Author { get; set; } // Links to User.Id

        [Column("post_id")]
        public int PostId { get; set; }

        [Column("created_at")]
        public DateTime Date { get; set; }
    }
}
