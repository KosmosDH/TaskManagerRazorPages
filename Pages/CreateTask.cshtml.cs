using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using TaskManagerRazorPages.Models;
using TaskManagerRazorPages.Services;
using TaskManagerRazorPages.Services.Implementations;

namespace TaskManagerRazorPages.Pages
{
    public class CreateTaskModel : PageModel
    {
        private readonly ITaskService _taskService; 
        public CreateTaskModel(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [BindProperty]
        [Required(ErrorMessage = "The task title should not be empty")]
        [StringLength(64, MinimumLength = 3, ErrorMessage = "The task title must be between 3 and 64 characters long")]
        public string Title { get; set; } = null!;

        [BindProperty]
        [MaxLength(256, ErrorMessage="Maximum length of description is 256 character long")]
        public string? Description { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();
            _taskService.CreateTask(Title, Description);
            return RedirectToPage("/Index");
        }
    }
}
