using MYAcademy_StayHolmProject.Dtos.DashboardDtos;

namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface IDashboardService
    {
        Task<ResultDashboardDto> GetDashboardDataAsync();
    }
}
