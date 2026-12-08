using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace RecipeBookMini.Models.ViewModels.Recipes
{
    public class RecipesEditViewModel
    {
        [Required]
        public Guid RecipeId { get; set; }

        [Required(ErrorMessage = "Recipe name is required.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 120 characters.")]
        [Display(Name = "Recipe Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "Category")]
        public Guid CategoryId { get; set; }

        public List<SelectListItem> Categories { get; set; } = new();

        [Required(ErrorMessage = "Ingredients / Products are required.")]
        [Display(Name = "Products / Ingredients")]
        public string Products { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preparation method is required.")]
        [Display(Name = "Preparation Method")]
        public string PreparationMethod { get; set; } = string.Empty;

        [Range(1, 1440, ErrorMessage = "Preparation time must be between 1 and 1440 minutes.")]
        [Display(Name = "Preparation Time (in minutes)")]
        public int PreparationTimeMinutes { get; set; }
    }
}
