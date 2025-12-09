using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace StackLoad.Models
{
    /// <summary>
    /// 기술 스택 데이터 모델
    /// </summary>
    [Table("techs")]
    public class TechStack : BaseModel
    {
        // DB Column: ID (NUMBER)
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        // DB Column: NAME (VARCHAR2)
        [Column("name")]
        public string Name { get; set; }

        // DB Column: CATEGORY (VARCHAR2)
        [Column("category")]
        public string Category { get; set; }

        // DB Column: DESCRIPTION (VARCHAR2)
        [Column("description")]
        public string Description { get; set; }

        // DB Column: POPULARITY (NUMBER) - Mapped from UserCount
        [Column("popularity")]
        public int UserCount { get; set; }
        
        // Version removed as it doesn't exist in DB table 'techs'
    }
}
