using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayHolmProject.Dtos.RegionDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class RegionService : IRegionService
    {
        private readonly IMongoCollection<Region> _regionCollection;
        private readonly IMapper _mapper;

        public RegionService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            _regionCollection = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName).GetCollection<Region>(mongoDbSettings.Value.RegionCollectionName);
            _mapper = mapper;
        }

        public async Task CreateRegionAsync(CreateRegionDto createRegionDto)
        {
            var value = _mapper.Map<Region>(createRegionDto);
            await _regionCollection.InsertOneAsync(value);
        }

        public async Task DeleteRegionAsync(string id)
        {
            await _regionCollection.DeleteOneAsync(x => x.RegionId == id);
        }

        public async Task<List<ResultRegionDto>> GetAllRegionsAsync()
        {
            var values = await _regionCollection.Find(x => true).SortBy(x => x.DisplayOrder).ToListAsync();
            return _mapper.Map<List<ResultRegionDto>>(values);
        }

        public async Task<GetByIdRegionDto> GetByIdRegionAsync(string id)
        {
            var value = await _regionCollection.Find(x => x.RegionId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdRegionDto>(value);
        }

        public async Task UpdateRegionAsync(UpdateRegionDto updateRegionDto)
        {
            var value = _mapper.Map<Region>(updateRegionDto);
            await _regionCollection.FindOneAndReplaceAsync(x => x.RegionId == value.RegionId, value);
        }

        public async Task<List<ResultRegionDto>> GetActiveRegionsAsync()
        {
            var values = await _regionCollection.Find(x => x.IsActive).SortBy(x => x.DisplayOrder).ToListAsync();
            return _mapper.Map<List<ResultRegionDto>>(values);
        }
    }
}
