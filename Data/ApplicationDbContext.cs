using Microsoft.EntityFrameworkCore;
using RecipeApp.Models;


namespace RecipeApp.Data  // <- важно!
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed категории
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Закуска", Description = "Закуски" },
                new Category { Id = 2, Name = "Обяд", Description = "Обяди" },
                new Category { Id = 3, Name = "Вечеря", Description = "Вечери" },
                new Category { Id = 4, Name = "Десерт", Description = "Десерти" },
                new Category { Id = 5, Name = "Салати", Description = "Салати" },
                new Category { Id = 6, Name = "Напитки", Description = "Напитки" },
                new Category { Id = 7, Name = "Предястия", Description = "Предястия" },
                new Category { Id = 8, Name = "Здравословни", Description = "Здравословни рецепти" }
            );
        }
    }
}
