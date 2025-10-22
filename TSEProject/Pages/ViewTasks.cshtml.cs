
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class ViewTasksModel : PageModel
    {
        private readonly FarmDbContext _context;

        public ViewTasksModel(FarmDbContext context)
        {
            _context = context;
        }

        public List<FarmTask> FarmTasks { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            var workerId = HttpContext.Session.GetInt32("WorkerId");
            //the admin can view all the tasks like in view fields
            if (isAdmin == "True")
            {

                FarmTasks = await _context.FarmTasks
                    .Include(t => t.Field)//this show the field that the task is on
                    .Include(t => t.Worker)//this shows the worker tjhe task is asigned to 
                    .OrderBy(t => t.FieldId)//this orders the tables by the field id the task is assignmed to
                    .ToListAsync();
            }
            else if (workerId.HasValue)
            {
                FarmTasks = await _context.FarmTasks
                    .Include(t => t.Field)//This will load the field data for the task 
                    .Include(t => t.Worker) //This will get the current workers data such as name 
                    .Where(t => t.WorkerId == workerId) // this will filter the tasks to only get the tasks where the tasks are assigned to the current worker that is signed in id
                    .ToListAsync();
            }
            else
            {
                return RedirectToPage("/Login");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostCompleteAsync(int id)
        {
            //this gets the info of the currently logged in user
            var isAdmin = HttpContext.Session.GetString("IsAdmin") == "True";
            var workerId = HttpContext.Session.GetInt32("WorkerId");
            var username = HttpContext.Session.GetString("Username");

            //this finds the task with the task id 
            var task = await _context.FarmTasks
                .Include(t => t.Field)
                .Include(t => t.Worker)
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null)
                return NotFound();

            if (!isAdmin && task.WorkerId != workerId)
                return RedirectToPage("/Login");

            // this saves all the info about the task to CompletedTasks
            var completed = new CompletedTask
            {
                TaskName = task.TaskName,
                TaskDescription = task.TaskDescription,
                CompletedBy = username,
                FieldId = task.FieldId,
                FieldLocation = task.Field?.Location ?? "Unknown",
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt
            };

            _context.CompletedTasks.Add(completed);

            //and this removes from live tasks
            _context.FarmTasks.Remove(task);

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
