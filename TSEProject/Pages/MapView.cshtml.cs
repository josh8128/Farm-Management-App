using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;

namespace TSEProject.Pages
{
    public class MapViewModel : PageModel
    {
        private readonly FarmDbContext _context;

        public MapViewModel(FarmDbContext context)
        {
            _context = context;
        }

        public Field Field { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            //this will get the field id opf the field the user clicked on to go to the view field page and then user the lat and lon values to show where the field is on google maps 
            Field = await _context.Fields.FirstOrDefaultAsync(f => f.FieldId == id);

            if (Field == null)
                return NotFound();

            return Page();
        }
    }
}
