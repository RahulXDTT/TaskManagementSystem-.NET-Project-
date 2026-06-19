using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagementSystem.DataAccessLayer.Models;
using TaskManagementSystem.Models;
using TaskManagementSystem.ServiceLayer;

namespace TaskManagementSystem.Controllers;

public class TaskController : Controller
{
    private static readonly string[] StatusOptions = ["Started", "InProgress", "Completed"];
    private readonly ITMSService _service;

    public TaskController(ITMSService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        try
        {
            List<TaskDetails> tasks = _service.GetAllTasks()
                .Select(t => new TaskDetails
                {
                    TaskId = t.TaskId,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    Status = t.Status,
                    AssignedUserId = t.AssignedUserId,
                    AssignedUsername = t.AssignedUser?.Username ?? string.Empty
                })
                .ToList();

            return View(tasks);
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return View(new List<TaskDetails>());
        }
    }

    public ActionResult Create()
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        PopulateTaskFormData();
        return View(new TaskDetails { DueDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TaskDetails task)
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        if (!ModelState.IsValid)
        {
            PopulateTaskFormData(task.AssignedUserId);
            return View(task);
        }

        try
        {
            TaskInfo dalTask = new()
            {
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Status = task.Status,
                AssignedUserId = task.AssignedUserId
            };

            bool result = _service.AddTask(dalTask);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Unable to create task. Verify assigned user.");
                PopulateTaskFormData(task.AssignedUserId);
                return View(task);
            }

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateTaskFormData(task.AssignedUserId);
            return View(task);
        }
    }

    public ActionResult Edit(int taskId)
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        try
        {
            TaskInfo? existing = _service.GetTaskById(taskId);
            if (existing is null)
            {
                return RedirectToAction(nameof(Index));
            }

            TaskDetails model = new()
            {
                TaskId = existing.TaskId,
                Title = existing.Title,
                Description = existing.Description,
                DueDate = existing.DueDate,
                Status = existing.Status,
                AssignedUserId = existing.AssignedUserId
            };

            PopulateTaskFormData(existing.AssignedUserId);
            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(TaskDetails task)
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        if (!ModelState.IsValid)
        {
            PopulateTaskFormData(task.AssignedUserId);
            return View(task);
        }

        try
        {
            TaskInfo dalTask = new()
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Status = task.Status,
                AssignedUserId = task.AssignedUserId
            };

            bool result = _service.UpdateTask(task.TaskId, dalTask);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Unable to update task.");
                PopulateTaskFormData(task.AssignedUserId);
                return View(task);
            }

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateTaskFormData(task.AssignedUserId);
            return View(task);
        }
    }

    public ActionResult Delete(int taskId)
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        try
        {
            TaskInfo? existing = _service.GetTaskById(taskId);
            if (existing is null)
            {
                return RedirectToAction(nameof(Index));
            }

            TaskDetails model = new()
            {
                TaskId = existing.TaskId,
                Title = existing.Title,
                Description = existing.Description,
                DueDate = existing.DueDate,
                Status = existing.Status,
                AssignedUserId = existing.AssignedUserId,
                AssignedUsername = existing.AssignedUser?.Username ?? string.Empty
            };

            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteTask(int taskId)
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        try
        {
            bool result = _service.DeleteTask(taskId);
            if (!result)
            {
                TempData["ErrorMessage"] = "Unable to delete task.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    public IActionResult SearchTask()
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SearchTask(string title)
    {
        if (!IsUserLoggedIn())
        {
            return RedirectToAction("Login", "User");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            ModelState.AddModelError(string.Empty, "Title is required.");
            return View();
        }

        try
        {
            TaskInfo? result = _service.SearchTask(title);
            if (result is null)
            {
                ViewBag.NotFoundMessage = "No task found with the entered title.";
                ViewBag.SearchTitle = title;
                return View();
            }

            TaskDetails model = new()
            {
                TaskId = result.TaskId,
                Title = result.Title,
                Description = result.Description,
                DueDate = result.DueDate,
                Status = result.Status,
                AssignedUserId = result.AssignedUserId,
                AssignedUsername = result.AssignedUser?.Username ?? string.Empty
            };

            ViewBag.SearchTitle = title;
            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View();
        }
    }

    private bool IsUserLoggedIn()
    {
        return HttpContext.Session.GetInt32("UserId").HasValue;
    }

    private void PopulateTaskFormData(int? selectedUserId = null)
    {
        List<SelectListItem> users = _service.GetAllUsers()
            .Select(u => new SelectListItem
            {
                Value = u.UserId.ToString(),
                Text = $"{u.UserId} - {u.Username}",
                Selected = selectedUserId.HasValue && selectedUserId.Value == u.UserId
            })
            .ToList();

        ViewBag.Users = users;
        ViewBag.Statuses = StatusOptions.Select(s => new SelectListItem
        {
            Value = s,
            Text = s
        }).ToList();
    }
}
