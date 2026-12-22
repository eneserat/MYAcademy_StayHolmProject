using AutoMapper;
using Microsoft.AspNetCore.Identity;
using MYAcademy_StayHolmProject.Dtos.AppUserDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public AppUserService(IMapper mapper, UserManager<AppUser> userManager)
        {
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task CreateAppuserAsync(CreateAppUserDto createAppUserDto)
        {
          
        }

        public Task DeActiveAppuserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAppuserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ResultAppUserDto>> GetAllAppUserAsync()
        {
            throw new NotImplementedException();
        }

        public Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAppuserAsync(UpdateAppUserDto updateAppUserDto)
        {
            throw new NotImplementedException();
        }
    }
}
