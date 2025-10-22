using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class LoginModel : PageModel
    {
        private readonly FarmDbContext _context;

        public LoginModel(FarmDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            //checks if the username and password are correct
            var worker = await _context.Workers
                .FirstOrDefaultAsync(w => w.Username == Username && w.Password == Password);

            if (worker != null)
            {
                // Save user info in session (simplified for now)
                HttpContext.Session.SetString("Username", worker.Username);
                HttpContext.Session.SetInt32("WorkerId", worker.WorkerId);
                HttpContext.Session.SetString("IsAdmin", worker.IsAdmin.ToString());

                if (worker.IsAdmin)
                    return RedirectToPage("/ManagerDashboard");
                else
                    return RedirectToPage("/WorkerDashboard");
            }

            //if the user types the incorrect password or username this will tell them also it wont allow them to login 
            ErrorMessage = "Invalid username or password";
            return Page();
        }
    }
}
