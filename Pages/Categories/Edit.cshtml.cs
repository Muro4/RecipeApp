using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecipeApp.Data;
using RecipeApp.Models;

namespace RecipeApp.Pages.Categories
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public EditModel(ApplicationDbContext db) => _db = db;

        [BindProperty] public Category Category { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var cat = await _db.Categories.FindAsync(id);
            if (cat == null) return NotFound();
            Category = cat;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var catInDb = await _db.Categories.FindAsync(Category.Id);
            if (catInDb == null) return NotFound();

            catInDb.Name = Category.Name;
            catInDb.Description = Category.Description;

            await _db.SaveChangesAsync();
            TempData["Success"] = "??????????? ???? ??????????? ???????!";
            return RedirectToPage("Index");
        }
    }
}