using RecipeBookMini.Data.Enums;
using RecipeBookMini.Services.DTOs.Recipes;
namespace RecipeBookMini.Models.ViewModels.Recipes
{
    public class RecipesIndexViewModel
    {
        public List<RecipesIndexDto> Recipes { get; set; } = new();
        public string? SearchTerm { get; set; }
        public CategoryType? CategoryFilter { get; set; }
    }
}
