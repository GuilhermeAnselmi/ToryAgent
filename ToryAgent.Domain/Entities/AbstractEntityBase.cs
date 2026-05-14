using System.ComponentModel.DataAnnotations;

namespace ToryAgent.Domain.Entities
{
    public abstract class AbstractEntityBase
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        [Required]
        public DateTime UpdatedAt { get; set; }
    }
}
