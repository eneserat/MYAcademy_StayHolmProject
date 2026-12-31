using MYAcademy_StayHolmProject.Dtos.DashboardDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;

      

        public DashboardService(ICategoryService categoryService,IHouseService houseService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
        }

        public async Task<ResultDashboardDto> GetDashboardDataAsync()
        {
            var houses = await _houseService.GetAllHousesAsync();
            var activeHouses = houses.Where(x => x.IsActive).ToList();
            var categories = await _categoryService.GetAllCategoriesAsync();

            var result = new ResultDashboardDto
            {
                TotalHouseCount = houses.Count,
                ActiveHouseCount = activeHouses.Count,
                TotalCategoryCount = categories.Count,
                FeaturedHouseCount = houses.Count(x => x.IsActive && x.IsFeatured),
                CategoryHouseCounts = categories.Where(category=>category.IsActive).Select(category=> new CategoryHouseCountDto
                {
                    CategoryName = category.CategoryName,
                    CategoryIcon = category.CategoryIcon,
                    HouseCount = activeHouses.Count(house =>
                    house.CategoryId == category.CategoryId)

                }). ToList(),
                LatestHouses = houses
                    .OrderByDescending(x => x.CreatedDate)
                    .Take(5)
                    .ToList()
            };

            return result;
        }

        
    }
}
