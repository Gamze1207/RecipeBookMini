using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeBookMini.Data.Enums;
using RecipeBookMini.Validation.RecipeValidation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RecipeBookMini.Models.ViewModels.Recipes
{
    public class RecipesCreateViewModel
    {
        [Required(ErrorMessage = "{0} е задължително поле")]
        [Display(Name = "Име на рецептата")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "{0} трябва да е между {2} и {1} символа")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} е задължително поле")]
        [DisplayName("Категория")]
        public Guid CategoryId { get; set; }

        [DisplayName("Типове категории")]
        public List<CategoryType> CategoryTypes { get; set; } = new();

        [Required(ErrorMessage = "{0} е задължително поле")]
        [Display(Name = "Продукти")]
        [MinimumIngredients(2)]
        public string Products { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} е задължително поле")]
        [Display(Name = "Начин на приготвяне")]
        public string PreparationMethod { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} е задължително поле")]
        [DisplayName("Време за приготвяне (минути)")]
        [Range(1, 1440, ErrorMessage = "Между {1} и {2} трябва да е полето {0}")]
        public int PreparationTimeMinutes { get; set; }

        public List<SelectListItem> Categories { get; set; } = new();
    }
}
