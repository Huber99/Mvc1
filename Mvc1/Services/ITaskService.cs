using Mvc1.Models;

namespace Mvc1.Services
{
    public interface ITaskService
    {
        // Получение всех задач пользователя
        Task<List<UserTask>> GetUserTasksAsync(int userId);

        // Получение задачи по ID (с проверкой владельца)
        Task<UserTask?> GetTaskByIdAsync(int taskId, int userId);

        // Создание новой задачи
        Task CreateTaskAsync(UserTask task, int userId, int[] selectedTagIds);

        // Обновление задачи
        Task<UserTask?> UpdateTaskAsync(UserTask task, int userId, int[] selectedTagIds);

        // Удаление задачи
        Task<bool> DeleteTaskAsync(int taskId, int userId);

        // Переключение отметки о выполнении
        Task ToggleTaskLogAsync(int taskId, int userId, DateTime date);
    }
}