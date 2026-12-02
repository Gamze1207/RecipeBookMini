using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBookMini.Data.Enums;
using RecipeBookMini.Models.ViewModels.Recipes;
using RecipeBookMini.Services.DTOs.Recipes;
using RecipeBookMini.Services.Interfaces;

namespace RecipeBookMini.Controllers
{
    public class RecipesController : Controller
    {
        private readonly IRecipeService _recipeService;
        private readonly IMapper _mapper;

        public RecipesController(IRecipeService recipeService, IMapper mapper)
        {
            _recipeService = recipeService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? searchTerm, CategoryType? categoryFilter)
        {
            var recipes = await _recipeService.GetAllAsync(searchTerm, categoryFilter);

            var viewModel = new RecipesIndexViewModel
            {
                Recipes = recipes,
                SearchTerm = searchTerm,
                CategoryFilter = categoryFilter
            };

            ViewData["SearchTerm"] = searchTerm;
            ViewData["CategoryFilter"] = categoryFilter;

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var model = new RecipesCreateViewModel
            {
                Categories = await BuildCategorySelectListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecipesCreateViewModel model)
        {
            if (model.CategoryId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Полето Категория е задължително.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await BuildCategorySelectListAsync();
                return View(model);
            }

            var recipeDto = _mapper.Map<RecipesCreateDto>(model);

            await _recipeService.CreateAsync(recipeDto);

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> BuildCategorySelectListAsync()
        {
            var categories = await _recipeService.GetAllCategoriesAsync();

            return categories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.Name
                })
                .ToList();
        }
    }
}
