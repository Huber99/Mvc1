using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc1.Models
{
    public class TaskTag
    {
        // Внешние ключи — имена должны совпадать с настройками в OnModelCreating
        public int UserTaskId { get; set; }
        public int TagId { get; set; }

        // Навигационные свойства
        [ForeignKey(nameof(UserTaskId))]
        public UserTask UserTask { get; set; }

        [ForeignKey(nameof(TagId))]
        public Tag Tag { get; set; }
    }
}