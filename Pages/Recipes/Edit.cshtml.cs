using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Data;
using RecipeApp.Models;

namespace RecipeApp.Pages.Recipes
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public EditModel(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [BindProperty] public Recipe Recipe { get; set; } = new();
        [BindProperty] public IFormFile? Image { get; set; }
        public List<Category> Categories { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var recipe = await _db.Recipes.FindAsync(id);
            if (recipe == null) return NotFound();

            Recipe = recipe;
            Categories = await _db.Categories.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Categories = await _db.Categories.ToListAsync();

            ModelState.Remove("Recipe.ImagePath");
            ModelState.Remove("Recipe.Category");

            if (!ModelState.IsValid) return Page();

            var recipeInDb = await _db.Recipes.FindAsync(Recipe.Id);
            if (recipeInDb == null) return NotFound();

            recipeInDb.Title = Recipe.Title;
            recipeInDb.Description = Recipe.Description;
            recipeInDb.Ingredients = Recipe.Ingredients;
            recipeInDb.Instructions = Recipe.Instructions;
            recipeInDb.PreparationTime = Recipe.PreparationTime;
            recipeInDb.Servings = Recipe.Servings;
            recipeInDb.Difficulty = Recipe.Difficulty;
            recipeInDb.AuthorName = Recipe.AuthorName;
            recipeInDb.CategoryId = Recipe.CategoryId;

            if (Image != null)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(Image.FileName).ToLower();
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("Image", "????????? ???????: jpg, jpeg, png, webp");
                    return Page();
                }

                var fileName = Guid.NewGuid() + ext;
                var path = Path.Combine(_env.WebRootPath, "uploads", fileName);
                using var stream = System.IO.File.Create(path);
                await Image.CopyToAsync(stream);
                recipeInDb.ImagePath = "/uploads/" + fileName;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "????????? ???? ??????????? ???????!";
            return RedirectToPage("Index");
        }
    }
}