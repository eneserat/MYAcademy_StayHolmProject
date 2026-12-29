using MYAcademy_StayHolmProject.Dtos.RegionDtos;

namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface IRegionService
    {
        Task<List<ResultRegionDto>> GetAllRegionsAsync();
        Task CreateRegionAsync(CreateRegionDto createRegionDto);
        Task UpdateRegionAsync(UpdateRegionDto updateRegionDto);
        Task DeleteRegionAsync(string id);
        Task<GetByIdRegionDto> GetByIdRegionAsync(string id);
        Task<List<ResultRegionDto>> GetActiveRegionsAsync();
    }
}
