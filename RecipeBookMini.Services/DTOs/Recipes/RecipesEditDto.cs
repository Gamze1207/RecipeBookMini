using RecipeBookMini.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeBookMini.Services.DTOs.Recipes
{
    public class RecipesEditDto
    {
        [Required]
        public Guid RecipeId { get; set; }

        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public Guid CategoryId { get; set; }

        public List<CategoryType> CategoryTypes { get; set; } = new();

        [Required]
        public string Products { get; set; } = string.Empty;

        [Required]
        public string PreparationMethod { get; set; } = string.Empty;

        [Range(1, 1440)]
        public int PreparationTimeMinutes { get; set; }
    }
}
