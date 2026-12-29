using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayHolmProject.Dtos.ReservationDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private static readonly string[] AvailabilityBlockingStatuses = { "Onay Bekliyor", "Onaylandı" };

        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;
        private readonly IHouseService _houseService;
        private readonly IMongoCollection<House> _houseCollection;

        public ReservationService(IMapper mapper,IOptions<DatabaseSettings> mongoDBSettings, IHouseService houseService)
        {
            _mapper = mapper;
            _houseService = houseService;
            var client = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _reservationCollection = database.GetCollection<Reservation>(mongoDBSettings.Value.ReservationCollectionName);
            _houseCollection = database.GetCollection<House>(mongoDBSettings.Value.HouseCollectionName);
        }

        public async Task CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var house= await _houseCollection.Find(x=>x.HouseId==createReservationDto.HouseId).FirstOrDefaultAsync();
            if (house == null)
            throw new Exception("Ev bulunamadı.");
            if(!house.IsActive)
                throw new Exception("Bu Ev Şuan da Rezervasyona Aktif değil.");
            if(createReservationDto.GuestCount > house.GuestCapacity)
                throw new Exception($"Misafir sayısı Ev'in maksimum kapasitesini aşıyor. Maksimum kapasite: {house.GuestCapacity}");
            if(createReservationDto.CheckInDate<DateTime.UtcNow.Date)
                throw new Exception("Giriş tarihi bugünden önce olamaz.");
            if(createReservationDto.CheckOutDate<=createReservationDto.CheckInDate)
                throw new Exception("Çıkış tarihi giriş tarihinden önce olamaz.");
            var hasConflict = await _reservationCollection.Find(x => x.HouseId == createReservationDto.HouseId && (x.Status == "Onay Bekliyor" || x.Status == "Onaylandı") && x.CheckInDate < createReservationDto.CheckOutDate && x.CheckOutDate > createReservationDto.CheckInDate).AnyAsync();
            if (hasConflict)
                throw new Exception("Bu tarihler arasında başka bir rezervasyon mevcut.");
            var totalDays = (createReservationDto.CheckOutDate - createReservationDto.CheckInDate).Days;
            var reservation = _mapper.Map<Reservation>(createReservationDto);
            reservation.TotalPrice = totalDays * house.PricePerNight;
            reservation.Status = "Onay Bekliyor";
            reservation.CreatedDate = DateTime.UtcNow;
            await _reservationCollection.InsertOneAsync(reservation);
        }

        public async Task DeleteReservationAsync(string id)
        {
           await _reservationCollection.DeleteOneAsync(x=>x.ReservationId==id);
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var values = await  _reservationCollection.Find(_ => true).ToListAsync();
            return _mapper.Map<List<ResultReservationDto>>(values);
        }

        public async Task<List<string>> GetReservedHouseIdsAsync(DateTime checkIn, DateTime checkOut)
        {
            var builder = Builders<Reservation>.Filter;
            var filter = builder.In(x => x.Status, AvailabilityBlockingStatuses)
                & builder.Lt(x => x.CheckInDate, checkOut)
                & builder.Gt(x => x.CheckOutDate, checkIn);

            var cursor = await _reservationCollection.DistinctAsync(x => x.HouseId, filter);
            return await cursor.ToListAsync();
        }

        public async Task<GetByIdReservationDto> GetByIdReservationAsync(string id)
        {
           var values = await _reservationCollection.Find(x=>x.ReservationId==id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReservationDto>(values);
        }

        public async Task UpdateReservationAsync(UpdateReservationDto updateReservationDto)
        {
           var updateReservation =  await _reservationCollection.Find(x=>x.ReservationId==updateReservationDto.ReservationId).FirstOrDefaultAsync();
            if(updateReservation == null)
                throw new Exception("Rezervasyon bulunamadı.");
            var house = await _houseCollection.Find(x => x.HouseId == updateReservation.HouseId).FirstOrDefaultAsync();
            if (house == null)
                throw new Exception("Ev bulunamadı.");
            if (!house.IsActive)
                throw new Exception("Bu Ev Şuan da Rezervasyona Aktif değil.");
            if (updateReservationDto.GuestCount > house.GuestCapacity)
                throw new Exception($"Misafir sayısı Ev'in maksimum kapasitesini aşıyor. Maksimum kapasite: {house.GuestCapacity}");
            if (updateReservationDto.CheckInDate < DateTime.UtcNow.Date)
                throw new Exception("Giriş tarihi bugünden önce olamaz.");
            if (updateReservationDto.CheckOutDate <= updateReservationDto.CheckInDate)
                throw new Exception("Çıkış tarihi giriş tarihinden önce olamaz.");
            var hasConflict = await _reservationCollection.Find(x => x.HouseId == updateReservation.HouseId && x.ReservationId != updateReservation.ReservationId && (x.Status == "Onay Bekliyor" || x.Status == "Onaylandı") && x.CheckInDate < updateReservationDto.CheckOutDate && x.CheckOutDate > updateReservationDto.CheckInDate).AnyAsync();
            if (hasConflict)
                throw new Exception("Bu tarihler arasında başka bir rezervasyon mevcut.");
            var totalDays = (updateReservationDto.CheckOutDate - updateReservationDto.CheckInDate).Days;
            updateReservation.TotalPrice = totalDays * house.PricePerNight;
            updateReservation.Status = "Onay Bekliyor";
            updateReservation.CreatedDate = DateTime.UtcNow;
            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == updateReservation.ReservationId, updateReservation);
        }
    }
}
