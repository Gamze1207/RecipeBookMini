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

        public async Task CreateAsync(string name, string products, string preparationMethod, int preparationTimeMinutes, Guid categoryId, List<CategoryType> categoryTypes)
        {
            var recipe = new Recipe
            {
                RecipeId = Guid.NewGuid(),
                Name = name,
                PreparationMethod = preparationMethod,
                PreparationTimeMinutes = preparationTimeMinutes,
                CategoryId = categoryId,
                CategoryTypes = categoryTypes ?? new List<CategoryType>(),
                Ingredients = new List<Ingredient>()
            };

            if (!string.IsNullOrWhiteSpace(products))
            {
                var ingredientNames = products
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

        public async Task<List<RecipeListDto>> GetAllAsync(string? searchTerm = null, CategoryType? categoryFilter = null)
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

            var recipes = await query
                .OrderBy(r => r.Name)
                .Select(r => new RecipeListDto
                {
                    RecipeId = r.RecipeId,
                    Name = r.Name,
                    CategoryName = r.Category != null ? r.Category.Name : string.Empty,
                    PreparationTimeMinutes = r.PreparationTimeMinutes,
                    Ingredients = r.Ingredients.Select(i => i.Name).ToList(),
                    CategoryTypes = r.CategoryTypes.ToList()
                })
                .ToListAsync();

            return recipes;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        }
    }
}
