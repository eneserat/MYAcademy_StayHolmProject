using MYAcademy_StayHolmProject.Dtos.HouseDtos;

namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);
        Task DeleteHouseAsync(string id);
        Task<GetByIdHouseDto> GetByIdHouseAsync(string id);
        Task<List<ResultHouseDto>> GetActiveHousesAsync();
        Task<List<ResultHouseDto>> SearchHousesAsync(HouseSearchDto search, IEnumerable<string> unavailableHouseIds);
        Task<List<ResultHouseDto>> GetFeaturedHousesAsync();
    }
}
