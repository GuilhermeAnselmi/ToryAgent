using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToryAgent.Domain.Entities.Enums;

namespace ToryAgent.Domain.Entities
{
    [Table("Scripts")]
    public class ScriptEntity : AbstractEntityBase
    {
        [Required]
        public string Script { get; set; }
        [Required]
        public ScriptTypeEnum ScriptType { get; set; }
        public string? Arguments { get; set; }
        public string? Description { get; set; }
    }
}
