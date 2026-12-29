using MYAcademy_StayHolmProject.Dtos.AboutDtos;

namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface IAboutService
    {
        Task<ResultAboutDto> GetAboutAsync();
        Task CreateAboutAsync(CreateAboutDto createAboutDto);
        Task UpdateAboutAsync(UpdateAboutDto updateAboutDto);
    }
}
