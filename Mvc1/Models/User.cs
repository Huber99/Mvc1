using System.ComponentModel.DataAnnotations;

namespace Mvc1.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string? AvatarPath { get; set; }

        public DateTime RegisteredAt { get; set; }

        public bool IsActive { get; set; } = true;

        // Навигационные свойства — используем UserTask, не Task!
        public ICollection<UserTask> Tasks { get; set; }
        public ICollection<Tag> Tags { get; set; }
    }
}