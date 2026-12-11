using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBookMini.Data.Enums;
using RecipeBookMini.Models.ViewModels.Recipes;
using RecipeBookMini.Services.DTOs.Recipes;
using RecipeBookMini.Services.Interfaces;

namespace RecipeBookMini.Controllers
{
    [Authorize(Roles = "Chef")]
    public class RecipesController : Controller
    {
        private readonly IRecipeService _recipeService;
        private readonly IMapper _mapper;

        public RecipesController(IRecipeService recipeService, IMapper mapper)
        {
            _recipeService = recipeService;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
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

        [HttpGet]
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
        [HttpGet]
        [Authorize(Roles = "Chef")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var dto = await _recipeService.GetForEditAsync(id);
            if (dto is null)
            {
                return NotFound();
            }

            var model = _mapper.Map<RecipesEditViewModel>(dto);
            model.Categories = await BuildCategorySelectListAsync();
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Chef")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, RecipesEditViewModel model)
        {
            if (id != model.RecipeId)
            {
                return BadRequest();
            }

            if (model.CategoryId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Полето Категория е задължително.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await BuildCategorySelectListAsync();
                return View(model);
            }

            if (!await _recipeService.RecipeIdExistsAsync(model.RecipeId))
            {
                return NotFound();
            }

            var dto = _mapper.Map<RecipesEditDto>(model);
            var updated = await _recipeService.UpdateAsync(dto);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Chef")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var dto = await _recipeService.GetForDeleteAsync(id);
            if (dto is null)
            {
                return NotFound();
            }

            var model = _mapper.Map<RecipesDeleteViewModel>(dto);
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Chef")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var deleted = await _recipeService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
