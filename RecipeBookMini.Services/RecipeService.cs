using Microsoft.EntityFrameworkCore;
using RecipeBookMini.Data;
using RecipeBookMini.Data.Entities;
using RecipeBookMini.Data.Enums;
using RecipeBookMini.Services.DTOs.Recipes;
using RecipeBookMini.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeBookMini.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly RecipeDbContext _db;

        public RecipeService(RecipeDbContext context)
        {
            _db = context;
        }

        public async Task CreateAsync(RecipesCreateDto dto)
        {
            var recipe = new Recipe
            {
                RecipeId = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                PreparationMethod = dto.PreparationMethod.Trim(),
                PreparationTimeMinutes = dto.PreparationTimeMinutes,
                CategoryId = dto.CategoryId,
                CategoryTypes = dto.CategoryTypes ?? new List<CategoryType>(),
                Ingredients = new List<Ingredient>()
            };

            if (!string.IsNullOrWhiteSpace(dto.Ingredients))
            {
                var ingredientNames = dto.Ingredients
                    .Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Distinct(StringComparer.OrdinalIgnoreCase);

                foreach (var ingredientName in ingredientNames)
                {
                    recipe.Ingredients.Add(new Ingredient
                    {
                        Name = ingredientName
                    });
                }
            }

            _db.Recipes.Add(recipe);
            await _db.SaveChangesAsync();
        }

        public async Task<List<RecipesIndexDto>> GetAllAsync(string? searchTerm = null, CategoryType? categoryFilter = null)
        {
            var query = _db.Recipes
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(r => r.Name.Contains(searchTerm));
            }

            if (categoryFilter.HasValue)
            {
                query = query.Where(r =>
                    (r.Category != null && r.Category.Type == categoryFilter.Value) ||
                    r.CategoryTypes.Contains(categoryFilter.Value));
            }

            return await query
                .OrderBy(r => r.Name)
                .Select(r => new RecipesIndexDto
                {
                    RecipeId = r.RecipeId,
                    Name = r.Name,
                    CategoryName = r.Category != null ? r.Category.Name : string.Empty,
                    PreparationTimeMinutes = r.PreparationTimeMinutes,
                    Ingredients = r.Ingredients.Select(i => i.Name).ToList(),
                    CategoryTypes = r.CategoryTypes.ToList()
                })
                .ToListAsync();
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        }

        public Task<bool> RecipeIdExistsAsync(Guid recipeId)
        {
            if (recipeId == Guid.Empty)
            {
                return Task.FromResult(false);
            }

            return _db.Recipes
                .AsNoTracking()
                .AnyAsync(r => r.RecipeId == recipeId);
        }
        public async Task<RecipesEditDto?> GetForEditAsync(Guid recipeId)
        {
            if (recipeId == Guid.Empty)
            {
                return null;
            }

            return await _db.Recipes
                .AsNoTracking()
                .Where(r => r.RecipeId == recipeId)
                .Select(r => new RecipesEditDto
                {
                    RecipeId = r.RecipeId,
                    Name = r.Name,
                    CategoryId = r.CategoryId,
                    CategoryTypes = r.CategoryTypes.ToList(),
                    Products = string.Join(", ", r.Ingredients.Select(i => i.Name)),
                    PreparationMethod = r.PreparationMethod,
                    PreparationTimeMinutes = r.PreparationTimeMinutes
                })
                .FirstOrDefaultAsync();
        }
        public async Task<bool> UpdateAsync(RecipesEditDto dto)
        {
            var recipe = await _db.Recipes
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.RecipeId == dto.RecipeId);

            if (recipe is null)
            {
                return false;
            }

            recipe.Name = dto.Name.Trim();
            recipe.CategoryId = dto.CategoryId;
            recipe.CategoryTypes = dto.CategoryTypes?.ToList() ?? new List<CategoryType>();
            recipe.PreparationMethod = dto.PreparationMethod.Trim();
            recipe.PreparationTimeMinutes = dto.PreparationTimeMinutes;

            recipe.Ingredients.Clear();
            foreach (var ingredient in ParseIngredients(dto.Products))
            {
                recipe.Ingredients.Add(ingredient);
            }

            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<RecipesDeleteDto?> GetForDeleteAsync(Guid recipeId)
        {
            if (recipeId == Guid.Empty)
            {
                return null;
            }

            return await _db.Recipes
                .AsNoTracking()
                .Where(r => r.RecipeId == recipeId)
                .Select(r => new RecipesDeleteDto
                {
                    RecipeId = r.RecipeId,
                    Name = r.Name,
                    CategoryName = r.Category != null ? r.Category.Name : null,
                    PreparationTimeMinutes = r.PreparationTimeMinutes
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAsync(Guid recipeId)
        {
            var recipe = await _db.Recipes.FirstOrDefaultAsync(r => r.RecipeId == recipeId);
            if (recipe is null)
            {
                return false;
            }

            _db.Recipes.Remove(recipe);
            await _db.SaveChangesAsync();
            return true;
        }

        private static List<Ingredient> ParseIngredients(string? rawIngredients)
        {
            if (string.IsNullOrWhiteSpace(rawIngredients))
            {
                return new List<Ingredient>();
            }

            return rawIngredients
                .Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(name => new Ingredient { Name = name })
                .ToList();
        }
    }
}
