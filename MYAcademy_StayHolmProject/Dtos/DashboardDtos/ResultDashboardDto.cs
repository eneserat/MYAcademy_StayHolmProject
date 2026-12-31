using MYAcademy_StayHolmProject.Dtos.HouseDtos;
namespace MYAcademy_StayHolmProject.Dtos.DashboardDtos
{
    public class ResultDashboardDto
    {
        public int TotalHouseCount { get; set; }
        public int ActiveHouseCount { get; set; }
        public int TotalCategoryCount { get; set; }
        public int FeaturedHouseCount { get; set; }

        public List<CategoryHouseCountDto> CategoryHouseCounts { get; set; } = new();

        public List<ResultHouseDto> LatestHouses { get; set; } = new();
    }
}
