using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeApi.Data;
using RecipeApi.Models;

namespace RecipeApi.Controllers.V1;

[ApiController]
[Route("v1/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly RecipeDbContext _context;

    public RecipesController(RecipeDbContext context)
    {
        _context = context;
        _context.Database.EnsureCreated(); // Ensure seed data is populated
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Recipe>>> GetRecipes(
        [FromQuery] string? ingredient,
        [FromQuery] string? category,
        [FromQuery] string? cuisine)
    {
        var query = _context.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Instructions)
            .Include(r => r.Nutrition)
            .AsQueryable();

        if (!string.IsNullOrEmpty(ingredient))
        {
            query = query.Where(r => r.Ingredients.Any(i => i.Name.ToLower().Contains(ingredient.ToLower())));
        }
        
        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(r => r.RecipeCategory.ToLower() == category.ToLower());
        }

        if (!string.IsNullOrEmpty(cuisine))
        {
            query = query.Where(r => r.RecipeCuisine.ToLower() == cuisine.ToLower());
        }

        return await query.ToListAsync();
    }

    [HttpGet("random")]
    public async Task<ActionResult<Recipe>> GetRandomRecipe()
    {
        var count = await _context.Recipes.CountAsync();
        if (count == 0)
        {
            return NotFound("No recipes found.");
        }

        var randomIndex = new Random().Next(0, count);
        var recipe = await _context.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Instructions)
            .Include(r => r.Nutrition)
            .Skip(randomIndex)
            .FirstOrDefaultAsync();

        if (recipe == null)
        {
            return NotFound();
        }

        return recipe;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Recipe>> GetRecipe(string id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Instructions)
            .Include(r => r.Nutrition)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        return recipe;
    }

    [HttpPost]
    public async Task<ActionResult<Recipe>> PostRecipe(Recipe recipe)
    {
        if (string.IsNullOrEmpty(recipe.Id))
        {
            recipe.Id = Guid.NewGuid().ToString();
        }

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRecipe), new { id = recipe.Id }, recipe);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchRecipe(string id, Recipe recipeUpdates)
    {
        var recipe = await _context.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Instructions)
            .Include(r => r.Nutrition)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        // Apply simple updates
        if (!string.IsNullOrEmpty(recipeUpdates.Name)) recipe.Name = recipeUpdates.Name;
        if (!string.IsNullOrEmpty(recipeUpdates.Description)) recipe.Description = recipeUpdates.Description;
        if (!string.IsNullOrEmpty(recipeUpdates.RecipeCategory)) recipe.RecipeCategory = recipeUpdates.RecipeCategory;
        if (!string.IsNullOrEmpty(recipeUpdates.RecipeCuisine)) recipe.RecipeCuisine = recipeUpdates.RecipeCuisine;
        if (!string.IsNullOrEmpty(recipeUpdates.PrepTime)) recipe.PrepTime = recipeUpdates.PrepTime;
        if (!string.IsNullOrEmpty(recipeUpdates.CookTime)) recipe.CookTime = recipeUpdates.CookTime;
        if (!string.IsNullOrEmpty(recipeUpdates.RecipeYield)) recipe.RecipeYield = recipeUpdates.RecipeYield;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRecipe(string id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
        {
            return NotFound();
        }

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
