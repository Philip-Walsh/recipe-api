using System.ComponentModel.DataAnnotations;

namespace RecipeApi.Models;

public class Recipe
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(100)]
    public string RecipeCategory { get; set; } = string.Empty;

    [MaxLength(100)]
    public string RecipeCuisine { get; set; } = string.Empty;

    [MaxLength(20)]
    public string PrepTime { get; set; } = string.Empty; // ISO 8601 (e.g., PT15M)

    [MaxLength(20)]
    public string CookTime { get; set; } = string.Empty; // ISO 8601

    [MaxLength(100)]
    public string RecipeYield { get; set; } = string.Empty;

    public List<Ingredient> Ingredients { get; set; } = new();

    public List<Instruction> Instructions { get; set; } = new();

    public Nutrition? Nutrition { get; set; }
}

public class Ingredient
{
    public int Id { get; set; }
    
    // Foreign key for EF Core
    public string RecipeId { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    [MaxLength(50)]
    public string Unit { get; set; } = string.Empty;
}

public class Instruction
{
    public int Id { get; set; }

    // Foreign key for EF Core
    public string RecipeId { get; set; } = string.Empty;

    public int StepNumber { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Text { get; set; } = string.Empty;
}

public class Nutrition
{
    public int Id { get; set; }

    // Foreign key for EF Core
    public string RecipeId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Calories { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Protein { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Fat { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Carbohydrates { get; set; } = string.Empty;
}
