using MYAcademy_StayHolmProject.Dtos.HeroDtos;


namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface IHeroService
    {
        Task<List<ResultHeroDto>> GetAllHeroAsync();
        Task CreateHeroAsync(CreateHeroDto createHeroDto);
        Task UpdateHeroAsync(UpdateHeroDto updateHeroDto);
        Task DeleteHeroAsync(int id);
        Task<GetByIdHeroDto> GetByIdHeroAsync(string id);

    }
}
