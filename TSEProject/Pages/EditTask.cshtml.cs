using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class EditTaskModel : PageModel
    {
        private readonly FarmDbContext _context;
        
        //this controuctor initializes the Farm database so that the database can be interacted with
        public EditTaskModel(FarmDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FarmTask FarmTask { get; set; }

        public List<Field> Fields { get; set; }
        public List<Worker> Workers { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");

            if (isAdmin != "True")
            {
                return RedirectToPage("/Login");
            }

            FarmTask = await _context.FarmTasks.FindAsync(id); //this gets the task that the admin wants to edit through the id of the task
            if (FarmTask == null)
            {
                return NotFound();
            }

            //this used to fill the drop down boxes for the field and workers if you want to change the farm and worker the task is assigned to 
            Fields = await _context.Fields.ToListAsync();
            Workers = await _context.Workers.ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");

            if (isAdmin != "True")
            {
                return RedirectToPage("/Login");
            }

            var existingTask = await _context.FarmTasks.FindAsync(FarmTask.TaskId);
            if (existingTask == null)
            {
                return NotFound();
            }

            //this fills the form with the already existing data from the task 
            existingTask.TaskName = FarmTask.TaskName;
            existingTask.TaskDescription = FarmTask.TaskDescription;
            existingTask.DueDate = FarmTask.DueDate;
            existingTask.FieldId = FarmTask.FieldId;
            existingTask.WorkerId = FarmTask.WorkerId;

            await _context.SaveChangesAsync();
            return RedirectToPage("ViewTasks");
        }
    }
}
