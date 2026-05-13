using System.ComponentModel.DataAnnotations;
using RecipeApp.Models;

namespace RecipeApp.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Ingredients { get; set; } = string.Empty;

        [Required]
        public string Instructions { get; set; } = string.Empty;

        [Range(1, 10000)]
        public int PreparationTime { get; set; }

        [Range(1, 1000)]
        public int Servings { get; set; }

        [Required]
        public string Difficulty { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        [Required]
        public string AuthorName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}