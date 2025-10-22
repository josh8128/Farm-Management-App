using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class AssignFieldsModel : PageModel
    {
        private readonly FarmDbContext _context;

        public AssignFieldsModel(FarmDbContext context)
        {
            _context = context;
        }

        public List<Worker> Workers { get; set; }
        public List<Field> Fields { get; set; }

        [BindProperty]
        public int SelectedWorkerId { get; set; }

        [BindProperty]
        public List<int> SelectedFieldIds { get; set; } = new List<int>();

        public async Task<IActionResult> OnGetAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");

            //Loads all of the workers and fields so that it can be used to fill a drop down for workers and selction list for fields
            Workers = await _context.Workers.ToListAsync();
            Fields = await _context.Fields.ToListAsync();
            return Page(); 
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");

            // Removes the user field assingnments where the worker that is currenly selected 
            //this allows the admin to remove and change what field workers are on
            var existing = _context.WorkerFields
                .Where(wf => wf.WorkerId == SelectedWorkerId);
            _context.WorkerFields.RemoveRange(existing);

            //  assigns the worker to the fields that the manger / admin selected 
            foreach (var fieldId in SelectedFieldIds)
            {
                _context.WorkerFields.Add(new WorkerField
                {
                    WorkerId = SelectedWorkerId,
                    FieldId = fieldId
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/AssignFields"); // reload page
        }
    }
}
