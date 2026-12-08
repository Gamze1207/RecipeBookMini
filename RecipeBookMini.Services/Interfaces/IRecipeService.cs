using RecipeBookMini.Data.Entities;
using RecipeBookMini.Data.Enums;
using RecipeBookMini.Services.DTOs.Recipes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeBookMini.Services.Interfaces
{
    public interface IRecipeService
    {
        Task<List<RecipesIndexDto>> GetAllAsync(string? searchTerm = null, CategoryType? categoryFilter = null);
        Task CreateAsync(RecipesCreateDto dto);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<bool> RecipeIdExistsAsync(Guid recipeId);
        Task<RecipesEditDto?> GetForEditAsync(Guid recipeId);
        Task<bool> UpdateAsync(RecipesEditDto dto);
        Task<RecipesDeleteDto?> GetForDeleteAsync(Guid recipeId);
        Task<bool> DeleteAsync(Guid recipeId);
    }
}
