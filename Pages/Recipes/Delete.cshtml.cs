using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Data;
using RecipeApp.Models;

namespace RecipeApp.Pages.Recipes
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public DeleteModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty] public Recipe Recipe { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var recipe = await _db.Recipes
                .Include(r => r.Category)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null) return NotFound();

            Recipe = recipe;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var recipe = await _db.Recipes.FindAsync(Recipe.Id);
            if (recipe == null) return NotFound();

            _db.Recipes.Remove(recipe);
            await _db.SaveChangesAsync();

            TempData["Success"] = "????????? ???? ??????? ???????!";
            return RedirectToPage("Index");
        }
    }
}