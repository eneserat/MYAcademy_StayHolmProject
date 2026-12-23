using MYAcademy_StayHolmProject.Dtos.CategoryDtos;

namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface ICategoryService
    {
        Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
        Task CreateCategoryAsync(CreateCategoryDto createCategoryDto);
        Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto);  
        Task DeleteCategoryAsync(string id);
        Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id);
        Task<List<ResultCategoryDto>> GetActiveCategoriesAsync();
    }
}
