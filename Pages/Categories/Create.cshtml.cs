using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecipeApp.Data;
using RecipeApp.Models;

namespace RecipeApp.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public CreateModel(ApplicationDbContext db) => _db = db;

        [BindProperty] public Category Category { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _db.Categories.Add(Category);
            await _db.SaveChangesAsync();

            TempData["Success"] = "??????????? ???? ???????? ???????!";
            return RedirectToPage("Index");
        }

        public void OnGet() { }
    }
}