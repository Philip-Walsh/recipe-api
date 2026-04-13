using Microsoft.EntityFrameworkCore;
using RecipeApi.Models;

namespace RecipeApi.Data;

public class RecipeDbContext : DbContext
{
    public RecipeDbContext(DbContextOptions<RecipeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Instruction> Instructions { get; set; }
    public DbSet<Nutrition> NutritionData { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Data
        modelBuilder.Entity<Recipe>().HasData(
            new Recipe
            {
                Id = "recipe_001",
                Name = "Classic Spaghetti Bolognese",
                Description = "A hearty, rich Italian meat sauce served over spaghetti.",
                RecipeCategory = "Main Course",
                RecipeCuisine = "Italian",
                PrepTime = "PT15M",
                CookTime = "PT30M",
                RecipeYield = "4 servings"
            }
        );

        modelBuilder.Entity<Ingredient>().HasData(
            new Ingredient { Id = 1, RecipeId = "recipe_001", Name = "spaghetti", Quantity = 400, Unit = "g" },
            new Ingredient { Id = 2, RecipeId = "recipe_001", Name = "ground beef", Quantity = 500, Unit = "g" },
            new Ingredient { Id = 3, RecipeId = "recipe_001", Name = "canned crushed tomatoes", Quantity = 400, Unit = "ml" }
        );

        modelBuilder.Entity<Instruction>().HasData(
            new Instruction { Id = 1, RecipeId = "recipe_001", StepNumber = 1, Text = "Boil a large pot of salted water." },
            new Instruction { Id = 2, RecipeId = "recipe_001", StepNumber = 2, Text = "Brown the beef in a skillet over medium heat." },
            new Instruction { Id = 3, RecipeId = "recipe_001", StepNumber = 3, Text = "Add tomatoes and simmer, then toss with cooked spaghetti." }
        );

        modelBuilder.Entity<Nutrition>().HasData(
            new Nutrition { Id = 1, RecipeId = "recipe_001", Calories = "600 kcal", Protein = "30g", Fat = "22g", Carbohydrates = "65g" }
        );
    }
}
