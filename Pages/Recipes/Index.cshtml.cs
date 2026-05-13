using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Data;
using RecipeApp.Models;

namespace RecipeApp.Pages.Recipes
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public IndexModel(ApplicationDbContext db) => _db = db;

        public List<Recipe> Recipes { get; set; } = new();
        public List<Category> Categories { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? Search { get; set; }
        [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
        [BindProperty(SupportsGet = true)] public string? Difficulty { get; set; }
        [BindProperty(SupportsGet = true)] public int? MaxTime { get; set; }
        [BindProperty(SupportsGet = true)] public string Sort { get; set; } = "newest";

        public async Task OnGetAsync()
        {
            var query = _db.Recipes.Include(r => r.Category).AsQueryable();

            if (!string.IsNullOrEmpty(Search))
                query = query.Where(r => r.Title.Contains(Search) ||
                                         r.Description.Contains(Search) ||
                                         r.Ingredients.Contains(Search) ||
                                         r.AuthorName.Contains(Search));

            if (CategoryId.HasValue) query = query.Where(r => r.CategoryId == CategoryId);
            if (!string.IsNullOrEmpty(Difficulty)) query = query.Where(r => r.Difficulty == Difficulty);
            if (MaxTime.HasValue) query = query.Where(r => r.PreparationTime <= MaxTime);

            query = Sort switch
            {
                "oldest" => query.OrderBy(r => r.CreatedAt),
                "name" => query.OrderBy(r => r.Title),
                "time" => query.OrderBy(r => r.PreparationTime),
                _ => query.OrderByDescending(r => r.CreatedAt)
            };

            Recipes = await query.ToListAsync();
            Categories = await _db.Categories.ToListAsync();
        }
    }
}