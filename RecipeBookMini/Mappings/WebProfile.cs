using AutoMapper;
using RecipeBookMini.Models.ViewModels.Recipes;
using RecipeBookMini.Services.DTOs.Recipes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RecipeBookMini.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            CreateMap<RecipesCreateDto, RecipesCreateViewModel>().ReverseMap();
            CreateMap<RecipesEditDto, RecipesEditViewModel>().ReverseMap();
            CreateMap<RecipesDeleteDto, RecipesDeleteViewModel>();
        }
    }
}
