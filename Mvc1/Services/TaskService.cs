using Microsoft.EntityFrameworkCore;
using Mvc1.Data;
using Mvc1.Models;

namespace Mvc1.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserTask>> GetUserTasksAsync(int userId)
        {
            return await _context.UserTasks  // ← UserTasks, не Tasks!
                .Include(t => t.Logs)
                .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                .Where(t => t.UserId == userId.ToString())
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<UserTask?> GetTaskByIdAsync(int taskId, int userId)
        {
            return await _context.UserTasks  // ← UserTasks
                .Include(t => t.Logs)
                .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId.ToString());
        }

        public async Task CreateTaskAsync(UserTask task, int userId, int[] selectedTagIds)
        {
            task.UserId = userId.ToString();
            task.CreatedAt = DateTime.UtcNow;
            task.IsArchived = false;

            _context.UserTasks.Add(task);  // ← UserTasks
            await _context.SaveChangesAsync();

            if (selectedTagIds != null && selectedTagIds.Any())
            {
                foreach (var tagId in selectedTagIds)
                {
                    var tag = await _context.Tags
                        .FirstOrDefaultAsync(t => t.Id == tagId && t.UserId == userId.ToString());

                    if (tag != null)
                    {
                        _context.TaskTags.Add(new TaskTag
                        {
                            UserTaskId = task.Id,
                            TagId = tagId
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task<UserTask?> UpdateTaskAsync(UserTask task, int userId, int[] selectedTagIds)
        {
            var existingTask = await GetTaskByIdAsync(task.Id, userId);
            if (existingTask == null) return null;

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.Color = task.Color;
            existingTask.Difficulty = task.Difficulty;
            existingTask.IsArchived = task.IsArchived;

            var existingTagIds = existingTask.TaskTags.Select(tt => tt.TagId).ToArray();
            var tagsToAdd = selectedTagIds?.Except(existingTagIds).ToArray() ?? new int[0];
            var tagsToRemove = existingTagIds.Except(selectedTagIds ?? new int[0]).ToArray();

            foreach (var tagId in tagsToRemove)
            {
                var taskTag = existingTask.TaskTags.FirstOrDefault(tt => tt.TagId == tagId);
                if (taskTag != null)
                {
                    _context.TaskTags.Remove(taskTag);
                }
            }

            foreach (var tagId in tagsToAdd)
            {
                var tag = await _context.Tags
                    .FirstOrDefaultAsync(t => t.Id == tagId && t.UserId == userId.ToString());

                if (tag != null)
                {
                    _context.TaskTags.Add(new TaskTag
                    {
                        UserTaskId = task.Id,
                        TagId = tagId
                    });
                }
            }

            await _context.SaveChangesAsync();
            return existingTask;
        }

        public async Task<bool> DeleteTaskAsync(int taskId, int userId)
        {
            var task = await GetTaskByIdAsync(taskId, userId);
            if (task == null) return false;

            _context.UserTasks.Remove(task);  // ← UserTasks
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task ToggleTaskLogAsync(int taskId, int userId, DateTime date)
        {
            var task = await GetTaskByIdAsync(taskId, userId);
            if (task == null) return;

            var normalizedDate = date.Date;

            var log = await _context.TaskLogs
                .FirstOrDefaultAsync(l => l.UserTaskId == taskId && l.Date == normalizedDate);

            if (log == null)
            {
                _context.TaskLogs.Add(new TaskLog
                {
                    UserTaskId = taskId,
                    Date = normalizedDate,
                    IsCompleted = true,
                    Note = null
                });
            }
            else
            {
                log.IsCompleted = !log.IsCompleted;
                _context.TaskLogs.Update(log);
            }

            await _context.SaveChangesAsync();
        }
    }
}