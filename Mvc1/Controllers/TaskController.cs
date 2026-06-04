using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mvc1.Data;
using Mvc1.Models;
using Mvc1.Services;

namespace Mvc1.Controllers
{
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly ApplicationDbContext _context;

        public TaskController(ITaskService taskService, ApplicationDbContext context)
        {
            _taskService = taskService;
            _context = context;
        }

        // Получение ID текущего пользователя из сессии (возвращает int?)
        private int? GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        // GET: /Task
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var tasks = await _taskService.GetUserTasksAsync(userId.Value);
            return View(tasks);
        }

        // GET: /Task/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var task = await _taskService.GetTaskByIdAsync(id, userId.Value);
            if (task == null) return NotFound();
            return View(task);
        }

        // GET: /Task/Create
        public async Task<IActionResult> Create()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            await LoadViewBags(userId.Value);
            return View();
        }

        // POST: /Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserTask task, int[] selectedTagIds)
        {
            if (ModelState.IsValid)
            {
                var userId = GetCurrentUserId();
                if (userId == null) return RedirectToAction("Login", "Account");

                await _taskService.CreateTaskAsync(task, userId.Value, selectedTagIds);
                return RedirectToAction(nameof(Index));
            }
            var userIdError = GetCurrentUserId();
            if (userIdError != null) await LoadViewBags(userIdError.Value);
            return View(task);
        }

        // GET: /Task/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var task = await _taskService.GetTaskByIdAsync(id, userId.Value);
            if (task == null) return NotFound();
            await LoadViewBags(userId.Value);
            ViewBag.SelectedTagIds = task.TaskTags.Select(tt => tt.TagId).ToArray();
            return View(task);
        }

        // POST: /Task/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserTask task, int[] selectedTagIds)
        {
            if (id != task.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var userId = GetCurrentUserId();
                if (userId == null) return RedirectToAction("Login", "Account");

                var updated = await _taskService.UpdateTaskAsync(task, userId.Value, selectedTagIds);
                if (updated == null) return NotFound();
                return RedirectToAction(nameof(Index));
            }
            var userIdError = GetCurrentUserId();
            if (userIdError != null) await LoadViewBags(userIdError.Value);
            return View(task);
        }

        // POST: /Task/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var success = await _taskService.DeleteTaskAsync(id, userId.Value);
            if (!success) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        // POST: /Task/ToggleLog/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLog(int id, DateTime date)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            await _taskService.ToggleTaskLogAsync(id, userId.Value, date);
            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task LoadViewBags(int userId, int? selectedTagId = null)
        {
            ViewBag.Tags = new SelectList(
                await _context.Tags.Where(t => t.UserId == userId.ToString()).ToListAsync(),
                "Id", "Name");
        }
    }
}