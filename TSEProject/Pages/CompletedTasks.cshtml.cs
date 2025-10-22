using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class CompletedTasksModel : PageModel
    {
        private readonly FarmDbContext _context;

        public CompletedTasksModel(FarmDbContext context)
        {
            _context = context;
        }

        public List<CompletedTask> CompletedTasks { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");

            //Only admins / managers should be allowed on this page so if a workers tryes to get on this page they will be taken back to menu 
            if (isAdmin != "True")
                return RedirectToPage("/Login");

            //creates a sorted list where task that are completed most recently are shown first so that an admin can be show all the completed tasks
            CompletedTasks = await _context.CompletedTasks
                .OrderByDescending(t => t.CompletedAt)
                .ToListAsync();

            return Page();
        }
    }
}
