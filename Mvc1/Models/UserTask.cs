using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc1.Models
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    public class UserTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public string? Description { get; set; }

        public string Color { get; set; } = "#808080";

        public Difficulty Difficulty { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsArchived { get; set; }

        // Внешний ключ (хранится как string, как и в User.Id? 
        // Лучше сделать int для единообразия)
        public string UserId { get; set; }

        // Навигационные свойства
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        public ICollection<TaskLog> Logs { get; set; }
        public ICollection<TaskTag> TaskTags { get; set; }
    }
}