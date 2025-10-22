using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class ViewFieldsModel : PageModel
    {
        private readonly FarmDbContext _context;

        public ViewFieldsModel(FarmDbContext context)
        {
            _context = context;
        }

        public List<Field> Fields { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToPage("/Login");
            //the admins gets to view all fields on the system wherease workers can only see fields assinged to them 
            if (isAdmin == "True")
            {
                //this gets all of the filds and will get the crop data from those fields
                Fields = await _context.Fields
                    .Include(f => f.Crop)
                    .ToListAsync();
            }
            else
            {
                //this will get the worker from the database using the currenly logged in username 
                var worker = await _context.Workers
                    .FirstOrDefaultAsync(w => w.Username == username);
                //if the worker doesnt exsist it will take them, back to the login page 
                if (worker == null)
                    return RedirectToPage("/Login");

                //this will get the fields that the current worker is assigned to an get the crops for that field
                Fields = await _context.WorkerFields
                    .Where(wf => wf.WorkerId == worker.WorkerId)
                    .Include(wf => wf.Field)
                        .ThenInclude(f => f.Crop)
                    .Select(wf => wf.Field)
                    .ToListAsync();
            }
            return Page();
        }
    }
}
