using RecipeBookMini.Data.Enums;
using RecipeBookMini.Services.DTOs.Recipes;
namespace RecipeBookMini.Models.ViewModels.Recipes
{
    public class RecipesIndexViewModel
    {
        public List<RecipeListDto> Recipes { get; set; } = new();
        public string? SearchTerm { get; set; }
        public CategoryType? CategoryFilter { get; set; }
    }
}
