

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSEProject.Data;
using TSEProject.Models;
using System.Diagnostics;

namespace TSEProject.Pages
{
    public class CreateFieldModel : PageModel
    {
        private readonly FarmDbContext _context;

        public CreateFieldModel(FarmDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Field Field { get; set; }

        public List<Crop> Crops { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {


            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToPage("/Login");
            //this gets all the crops so that it can be used in a drop down list 
            Crops = await _context.Crops.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Debug.WriteLine("OnPostAsync triggered");

            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
            {
                Debug.WriteLine("Not an admin, redirecting to login.");
                return RedirectToPage("/Login");
            }

            Crops = await _context.Crops.ToListAsync();

            if (!ModelState.IsValid)
            {
                //checks if there are any errors whith the user inputed data such as the fieldname not being entered 
                Debug.WriteLine("ModelState is invalid.");
                foreach (var entry in ModelState)
                {
                    foreach (var error in entry.Value.Errors)
                    {
                        Debug.WriteLine($"Field: {entry.Key} - Error: {error.ErrorMessage}");
                    }
                }
                return Page();
            }

            Debug.WriteLine($"FieldName: {Field.Location}");
            Debug.WriteLine($"Latitude: {Field.Latitude}");
            Debug.WriteLine($"Longitude: {Field.Longitude}");
            Debug.WriteLine($"CropId: {Field.CropId}");

            try
            {
                _context.Fields.Add(Field); //adds the new field to the database 
                await _context.SaveChangesAsync();
                Debug.WriteLine("Field saved successfully.");
                return RedirectToPage("/ViewFields");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception occurred: " + ex.Message);
                return Page();
            }
        }
    }
}
