using MYAcademy_StayHolmProject.Dtos.AppUserDtos;

namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUserAsync();
        Task CreateAppuserAsync(CreateAppUserDto createAppUserDto);
        Task UpdateAppuserAsync(UpdateAppUserDto updateAppUserDto);
        Task DeActiveAppuserAsync(string id);
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id); 
    }
}
