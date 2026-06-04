using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc1.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        // Внешний ключ
        public string UserId { get; set; }

        // Навигационные свойства
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        public ICollection<TaskTag> TaskTags { get; set; }
    }
}