using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TaskManagerRazorPages.Exceptions;
using TaskManagerRazorPages.Models;
using TaskManagerRazorPages.Services;

namespace TaskManagerRazorPages.Pages
{
    public class EditTaskModel : PageModel
    {
        private readonly ITaskService _taskService;
        public EditTaskModel(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [BindProperty(Name = "id", SupportsGet = true)]
        public long? TaskId { get; set; }

        private IActionResult RedirectToHome(string? errorMessage = null)
        {
            return RedirectToPage("/Index", new { 
            error = errorMessage
            });
        }

        public IActionResult OnGetDeleteTask()
        {
            if (TaskId == null)
                return RedirectToHome("The task ID is not specified");
            try
            {
                _taskService.DeleteTask((long)TaskId);
            }
            catch (TaskNotFoundException)
            {
                return RedirectToHome($"Task with id {TaskId} not exist");
            }
                
            return RedirectToHome();
        }

        public IActionResult OnGetStatusTask()
        {
            if (TaskId == null)
                return RedirectToHome("The task ID is not specified");
            try
            {
                _taskService.ChangeStatusTask((long)TaskId);
            }
            catch (TaskNotFoundException)
            {
                return RedirectToHome($"Task with id {TaskId} not exist");
            }

            return RedirectToHome();
        }

        [BindProperty]
        [Required(ErrorMessage = "The task title should not be empty")]
        [StringLength(64, MinimumLength = 3, ErrorMessage = "The task title must be between 3 and 64 characters long")]
        public required string Title { get; set; }
        [BindProperty]
        [MaxLength(256, ErrorMessage = "Maximum length of description is 256 character long")]
        public string? Description { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "The date and time of the task creation must be specified")]
        public required DateTime CreatedAt { get; set; }

        public IActionResult OnGet()
        {
            if (TaskId == null)
                return RedirectToHome("The task ID is not specified");

            UserTask? task = _taskService.GetTaskById((long)TaskId);

            if (task == null)
                return RedirectToHome($"Task with id {TaskId} not exist");

            Title = task.Title;
            Description = task.Description;
            CreatedAt = task.CreatedAt;

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            if (TaskId == null)
                return RedirectToHome("The task ID is not specified");

            UserTask? task = _taskService.GetTaskById((long)TaskId);

            if (task == null)
                return RedirectToHome($"Task with id {TaskId} not exist");

            task.Title = Title;
            task.Description = Description;
            task.CreatedAt = CreatedAt;
            return RedirectToHome();
        }
    }
}
