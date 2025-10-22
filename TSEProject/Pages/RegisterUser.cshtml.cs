using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class RegisterUserModel : PageModel
    {
        private readonly FarmDbContext _context;

        public RegisterUserModel(FarmDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Worker Worker { get; set; }

        public IActionResult OnGet()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");

            if (!ModelState.IsValid)
                return Page();
            //add the newly made worker info to the workers table 
            _context.Workers.Add(Worker);
            await _context.SaveChangesAsync();

            return RedirectToPage("/ManagerDashboard");
        }
    }
}
