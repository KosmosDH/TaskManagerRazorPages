using TaskManagerRazorPages.Models;

namespace TaskManagerRazorPages.Services
{
    public interface ITaskService
    {
        List<UserTask> GetTasks();
        public void CreateTask(string title, string? description);
    }
}
