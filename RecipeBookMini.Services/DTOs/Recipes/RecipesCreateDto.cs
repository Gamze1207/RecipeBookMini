using RecipeBookMini.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeBookMini.Services.DTOs.Recipes
{
    public class RecipesCreateDto
    {
        public string Name { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string Ingredients { get; set; } = string.Empty;

        public string PreparationMethod { get; set; } = string.Empty;

        public int PreparationTimeMinutes { get; set; }

        public Guid CategoryId { get; set; }

        public List<CategoryType> CategoryTypes { get; set; } = new();
    }
}
