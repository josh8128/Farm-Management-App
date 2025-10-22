using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class CreateTaskModel : PageModel
    {
        private readonly FarmDbContext _context;

        public CreateTaskModel(FarmDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FarmTask FarmTask { get; set; }

        public List<Field> Fields { get; set; } = new();
        public List<Worker> Workers { get; set; } = new();

        [BindProperty]
        public bool LoadEligibleWorkers { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");
            
            //gets the names of the fields so it can be shown in a drop down box
            Fields = await _context.Fields.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");

            Fields = await _context.Fields.ToListAsync();

            
            if (Request.Form["load"] == "true")
            {
                if (FarmTask.FieldId > 0)
                {   
                    //show the workers that are Eligigible meaning if they are working in the current field that the task is being made for they can be given the task
                    Workers = await _context.WorkerFields
                        .Where(wf => wf.FieldId == FarmTask.FieldId)
                        .Select(wf => wf.Worker)
                        .ToListAsync();
                }
                return Page();
            }

            Workers = await _context.WorkerFields
                .Where(wf => wf.FieldId == FarmTask.FieldId)
                .Select(wf => wf.Worker)
                .ToListAsync();

            if (!ModelState.IsValid)
                return Page();

            FarmTask.Status = "In Progress"; //this sets the task to in progress 
            FarmTask.CreatedAt = DateTime.Now; // this sets the time the task was created at to the current time 

            _context.FarmTasks.Add(FarmTask);//this adds the task to the tasks database
            await _context.SaveChangesAsync();

            return RedirectToPage("ViewTasks");
        }
    }
}
