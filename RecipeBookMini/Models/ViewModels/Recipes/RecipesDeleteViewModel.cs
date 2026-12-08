using System.ComponentModel.DataAnnotations;

namespace RecipeBookMini.Models.ViewModels.Recipes
{
    public class RecipesDeleteViewModel
    {
        public Guid RecipeId { get; set; }

        [Display(Name = "Recipe Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public string? CategoryName { get; set; }

        [Display(Name = "Preparation Time (min)")]
        public int PreparationTimeMinutes { get; set; }
    }
}
