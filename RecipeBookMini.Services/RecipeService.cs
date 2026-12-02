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
    }
}
