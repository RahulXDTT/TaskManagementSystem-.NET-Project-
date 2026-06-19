using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.DataAccessLayer.Data;
using TaskManagementSystem.DataAccessLayer.Models;

namespace TaskManagementSystem.DataAccessLayer.Repository;

public class TMSRepository : ITMSRepository
{
    private readonly TaskDbContext _context;

    public TMSRepository(TaskDbContext context)
    {
        _context = context;
    }

    public User? ValidateUser(string uname, string password)
    {
        try
        {
            return _context.Users.FirstOrDefault(u => u.Username == uname && u.Password == password);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while validating user.", ex);
        }
    }

    public bool RegisterUser(User user)
    {
        try
        {
            bool userExists = _context.Users.Any(u => u.Username == user.Username || u.Email == user.Email);
            if (userExists)
            {
                return false;
            }

            _context.Users.Add(user);
            return _context.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while registering user.", ex);
        }
    }

    public bool UpdatePassword(int userId, string password)
    {
        try
        {
            User? user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user is null)
            {
                return false;
            }

            user.Password = password;
            return _context.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while updating password.", ex);
        }
    }

    public List<TaskInfo> GetAllTasks()
    {
        try
        {
            return _context.Tasks
                .Include(t => t.AssignedUser)
                .OrderBy(t => t.DueDate)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while retrieving tasks.", ex);
        }
    }

    public bool AddTask(TaskInfo task)
    {
        try
        {
            bool userExists = _context.Users.Any(u => u.UserId == task.AssignedUserId);
            if (!userExists)
            {
                return false;
            }

            _context.Tasks.Add(task);
            return _context.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while adding task.", ex);
        }
    }

    public bool UpdateTask(int taskId, TaskInfo task)
    {
        try
        {
            TaskInfo? existingTask = _context.Tasks.FirstOrDefault(t => t.TaskId == taskId);
            if (existingTask is null)
            {
                return false;
            }

            bool userExists = _context.Users.Any(u => u.UserId == task.AssignedUserId);
            if (!userExists)
            {
                return false;
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.DueDate = task.DueDate;
            existingTask.Status = task.Status;
            existingTask.AssignedUserId = task.AssignedUserId;

            return _context.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while updating task.", ex);
        }
    }

    public bool DeleteTask(int taskId)
    {
        try
        {
            TaskInfo? existingTask = _context.Tasks.FirstOrDefault(t => t.TaskId == taskId);
            if (existingTask is null)
            {
                return false;
            }

            _context.Tasks.Remove(existingTask);
            return _context.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while deleting task.", ex);
        }
    }

    public TaskInfo? SearchTask(string title)
    {
        try
        {
            return _context.Tasks
                .Include(t => t.AssignedUser)
                .FirstOrDefault(t => t.Title.ToLower() == title.ToLower());
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while searching task.", ex);
        }
    }

    public TaskInfo? GetTaskById(int taskId)
    {
        try
        {
            return _context.Tasks
                .Include(t => t.AssignedUser)
                .FirstOrDefault(t => t.TaskId == taskId);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while retrieving task details.", ex);
        }
    }

    public List<User> GetAllUsers()
    {
        try
        {
            return _context.Users.OrderBy(u => u.Username).ToList();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error while retrieving users.", ex);
        }
    }
}
