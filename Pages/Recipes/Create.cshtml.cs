using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Data;
using RecipeApp.Models;

namespace RecipeApp.Pages.Recipes
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public CreateModel(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [BindProperty] public Recipe Recipe { get; set; } = new();
        [BindProperty] public IFormFile? Image { get; set; }
        public List<Category> Categories { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = await _db.Categories.ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Categories = await _db.Categories.ToListAsync();

            if (!ModelState.IsValid) return Page();

            if (Image != null)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(Image.FileName).ToLower();
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("Image", "Непозволен файлов формат!: jpg, jpeg, png, webp");
                    return Page();
                }

                var fileName = Guid.NewGuid() + ext;
                var path = Path.Combine(_env.WebRootPath, "uploads", fileName);
                using var stream = System.IO.File.Create(path);
                await Image.CopyToAsync(stream);
                Recipe.ImagePath = "/uploads/" + fileName;
            }
            else
            {
                Recipe.ImagePath = "/uploads/default.jpg";
            }

            Recipe.CreatedAt = DateTime.Now;
            _db.Recipes.Add(Recipe);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Рецептата е добавена успешно!";
            return RedirectToPage("Index");
        }
    }
}