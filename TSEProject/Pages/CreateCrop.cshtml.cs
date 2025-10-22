using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class CreateCropModel : PageModel
    {
        private readonly FarmDbContext _context;

        public CreateCropModel(FarmDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Crop Crop { get; set; }

        public IActionResult OnGet()
        {
            //Only admins / managers should be allowed on this page so if a workers tryes to get on this page they will be taken back to menu 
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

            _context.Crops.Add(Crop);// this adds new crop to the database
            await _context.SaveChangesAsync();

            return RedirectToPage("/ViewFields");
        }
    }
}
