using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace StackLoad.Models
{
    /// <summary>
    /// 유저 데이터 모델
    /// </summary>
    [Table("users")]
    public class User : BaseModel
    {
        // DB Column: ID (VARCHAR2)
        [PrimaryKey("id", false)]
        public string Id { get; set; }
        
        // DB Column: NAME (VARCHAR2)
        [Column("name")]
        public string Name { get; set; }
        
        // DB Column: EMAIL (VARCHAR2)
        [Column("email")]
        public string Email { get; set; }
        
        // DB Column: USER_LEVEL (VARCHAR2) - Mapped from Role
        // Note: In Supabase schema it's 'level' enum
        [Column("level")] 
        public string Role { get; set; }
        
        // DB Column: CREATED_AT (DATE) - Mapped from JoinDate
        [Column("created_at")]
        public DateTime JoinDate { get; set; }
        
        // DB Column: POSTS_COUNT (NUMBER) - Mapped from Posts
        [Column("posts_count")]
        public int Posts { get; set; }

        // DB Column: REPORT_COUNT (NUMBER)
        [Column("report_count")]
        public int ReportCount { get; set; }

        // DB Column: STATUS (VARCHAR2) - 'active' or 'banned'
        [Column("status")]
        public string Status { get; set; }
    }
}
