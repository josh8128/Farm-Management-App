using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TSEProject.Data;
using TSEProject.Models;


//This doesnt need the  isAdmin check since  both workers and admins can view this page 
namespace TSEProject.Pages
{
    public class CropDetailsModel : PageModel
    {
        private readonly FarmDbContext _context;

        public CropDetailsModel(FarmDbContext context)
        {
            _context = context;
        }

        public Crop? Crop { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            //This get all of the info about the crop from it id
            Crop = await _context.Crops.FindAsync(id);

            // if no crops exist this will just show error 404 not found error
            if (Crop == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
