using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace StackLoad.Models
{
    [Table("reports")]
    public class Report : BaseModel
    {
        [PrimaryKey("id")]
        public int Id { get; set; }

        [Column("reporter_id")]
        public string ReporterId { get; set; }

        [Column("reason")]
        public string Reason { get; set; }

        [Column("status")]
        public string Status { get; set; } // Using string for Enum mapping simplicity, or we can use Enum string conversion

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("post_id")]
        public int? PostId { get; set; }

        [Column("comment_id")]
        public int? CommentId { get; set; }

        // Relationships
        // Note: For deep fetching, these might need proper configuration in Supabase client
        // Assuming simplistic fetching for now, or separate fetches if relations are complex.
    }
}
