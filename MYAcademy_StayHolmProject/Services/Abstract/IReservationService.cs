using MYAcademy_StayHolmProject.Dtos.ReservationDtos;

namespace MYAcademy_StayHolmProject.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
        Task CreateReservationAsync(CreateReservationDto createReservationDto);
        Task UpdateReservationAsync(UpdateReservationDto updateReservationDto);
        Task DeleteReservationAsync(string id);
        Task<GetByIdReservationDto> GetByIdReservationAsync(string id);
    }
}
