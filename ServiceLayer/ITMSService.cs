using TaskManagementSystem.DataAccessLayer.Models;

namespace TaskManagementSystem.ServiceLayer;

public interface ITMSService
{
    User? ValidateUser(string uname, string password);

    bool RegisterUser(User user);

    bool UpdatePassword(int userId, string password);

    List<TaskInfo> GetAllTasks();

    bool AddTask(TaskInfo task);

    bool UpdateTask(int taskId, TaskInfo task);

    bool DeleteTask(int taskId);

    TaskInfo? SearchTask(string title);

    TaskInfo? GetTaskById(int taskId);

    List<User> GetAllUsers();
}
