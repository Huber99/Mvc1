using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc1.Models
{
    public class TaskLog
    {
        public int Id { get; set; }

        // Внешний ключ на задачу (должно совпадать с именем в TaskTag)
        public int UserTaskId { get; set; }

        public DateTime Date { get; set; }

        public bool IsCompleted { get; set; }

        public string? Note { get; set; }

        // Навигационное свойство
        [ForeignKey(nameof(UserTaskId))]
        public UserTask UserTask { get; set; }
    }
}