using TaskManagementSystem.DataAccessLayer.Models;
using TaskManagementSystem.DataAccessLayer.Repository;

namespace TaskManagementSystem.ServiceLayer;

public class TMSService : ITMSService
{
    private readonly ITMSRepository _repository;

    public TMSService(ITMSRepository repository)
    {
        _repository = repository;
    }

    public User? ValidateUser(string uname, string password) => _repository.ValidateUser(uname, password);

    public bool RegisterUser(User user) => _repository.RegisterUser(user);

    public bool UpdatePassword(int userId, string password) => _repository.UpdatePassword(userId, password);

    public List<TaskInfo> GetAllTasks() => _repository.GetAllTasks();

    public bool AddTask(TaskInfo task) => _repository.AddTask(task);

    public bool UpdateTask(int taskId, TaskInfo task) => _repository.UpdateTask(taskId, task);

    public bool DeleteTask(int taskId) => _repository.DeleteTask(taskId);

    public TaskInfo? SearchTask(string title) => _repository.SearchTask(title);

    public TaskInfo? GetTaskById(int taskId) => _repository.GetTaskById(taskId);

    public List<User> GetAllUsers() => _repository.GetAllUsers();
}
