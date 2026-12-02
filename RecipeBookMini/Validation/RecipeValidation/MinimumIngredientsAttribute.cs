using System.ComponentModel.DataAnnotations;

namespace RecipeBookMini.Validation.RecipeValidation
{
    public class MinimumIngredientsAttribute : ValidationAttribute
    {
        private readonly int _minCount;

        public MinimumIngredientsAttribute(int minCount)
        {
            _minCount = minCount;
            ErrorMessage = $"Полето {{0}} трябва да съдържа поне {_minCount} съставки.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string products || string.IsNullOrWhiteSpace(products))
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }

            var count = products
                .Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Count(p => !string.IsNullOrWhiteSpace(p));

            if (count < _minCount)
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }

            return ValidationResult.Success;
        }
    }
}
