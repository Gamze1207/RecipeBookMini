using RecipeBookMini.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeBookMini.Services.DTOs.Recipes
{
    public class RecipesIndexDto
    {
        public Guid RecipeId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public int PreparationTimeMinutes { get; set; }

        public List<string> Ingredients { get; set; } = new();

        public List<CategoryType> CategoryTypes { get; set; } = new();
    }
}
