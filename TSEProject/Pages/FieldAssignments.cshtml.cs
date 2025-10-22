using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class FieldAssignmentsModel : PageModel
    {
        private readonly FarmDbContext _context;

        public FieldAssignmentsModel(FarmDbContext context)
        {
            _context = context;
        }

        public List<Field> Fields { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");
            //this is used to fill tables where it will get the field and then show all the workers assigned to that field inside it 
            Fields = await _context.Fields
                .Include(f => f.WorkerFields)
                    .ThenInclude(wf => wf.Worker)
                .ToListAsync();

            return Page();
        }
    }
}
