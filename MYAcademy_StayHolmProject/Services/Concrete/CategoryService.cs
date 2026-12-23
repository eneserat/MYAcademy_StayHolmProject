using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayHolmProject.Dtos.CategoryDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;

        public CategoryService(IMapper mapper,IOptions<DatabaseSettings>mongoDbSettings)
        {
            var mongoClient= new MongoClient(mongoDbSettings.Value.ConnectionString);
            _categoryCollection = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName).GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _mapper = mapper;
        }

        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var value = _mapper.Map<Category>(createCategoryDto);
            await _categoryCollection.InsertOneAsync(value);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
           var values = await _categoryCollection.Find(x=>true).ToListAsync();
           return _mapper.Map<List<ResultCategoryDto>>(values); 
        }

        public async Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id)
        {
           var value = await _categoryCollection.Find(x=>x.CategoryId==id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCategoryDto>(value);

        }

        public async Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
           var value = _mapper.Map<Category>(updateCategoryDto);
              await _categoryCollection.FindOneAndReplaceAsync(x=>x.CategoryId==value.CategoryId,value);
        }
        public async Task<List<ResultCategoryDto>> GetActiveCategoriesAsync()
        {
            var values = await _categoryCollection.Find(x => x.IsActive).ToListAsync();
            return _mapper.Map<List<ResultCategoryDto>>(values);
        }
    }
}
