using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayHolmProject.Dtos.CategoryDtos;
using MYAcademy_StayHolmProject.Dtos.HeroDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class HeroService : IHeroService
    {
        private readonly IMongoCollection<Hero> _heroCollection;
        private readonly IMapper _mapper;

        public HeroService(IOptions<DatabaseSettings>databaseSettings, IMapper mapper)
        {
            var settings = databaseSettings.Value;

            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            _heroCollection = database.GetCollection<Hero>("Heroes");

            _mapper = mapper;

        }

        public async Task CreateHeroAsync(CreateHeroDto createHeroDto)
        {
            var hero = _mapper.Map<Hero>(createHeroDto);

            hero.IsActive = true;

            await _heroCollection.InsertOneAsync(hero);
        }

        public async Task<List<ResultHeroDto>> GetAllHeroAsync()
        {
            var heroes = await _heroCollection.Find(_ => true).ToListAsync();

            return _mapper.Map<List<ResultHeroDto>>(heroes);
        }

        public async Task<GetByIdHeroDto> GetByIdHeroAsync(string id)
        {
            var hero = await _heroCollection
                .Find(x => x.HeroId == id)
                .FirstOrDefaultAsync();

            if (hero == null)
                throw new KeyNotFoundException("Hero bulunamadı.");

            return _mapper.Map<GetByIdHeroDto>(hero);
        }

        public async Task UpdateHeroAsync(UpdateHeroDto updateHeroDto)
        {
            var hero = await _heroCollection
                .Find(x => x.HeroId == updateHeroDto.HeroId)
                .FirstOrDefaultAsync();

            if (hero == null)
                throw new KeyNotFoundException("Hero bulunamadı.");

            _mapper.Map(updateHeroDto, hero);

            await _heroCollection.ReplaceOneAsync(
                x => x.HeroId == updateHeroDto.HeroId,
                hero
            );
        }

        public async Task DeleteHeroAsync(string id)
        {
            var result = await _heroCollection.DeleteOneAsync(
                x => x.HeroId == id
            );

            if (result.DeletedCount == 0)
                throw new KeyNotFoundException("Hero bulunamadı.");
        }

        public Task DeleteHeroAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<GetByIdHeroDto> GetByIdHeroAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
