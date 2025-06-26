using TaskManagerRazorPages.Models;

namespace TaskManagerRazorPages.Services
{
    public interface ITaskService
    {
        List<UserTask> GetTasks();
        public void CreateTask(string title, string? description);
        public UserTask? GetTaskById(long id);
        public void DeleteTask(long id);
        public void ChangeStatusTask(long id);
        public void ChangeStatusTask(long id, bool isDone);
    }
}
