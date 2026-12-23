using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayHolmProject.Dtos.HouseDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private const string HouseImageFolder = "images/houses";

        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;

        public HouseService(IMapper mapper,IOptions<DatabaseSettings>mongoDbSettings, IWebHostEnvironment environment)
        {
            var mongoClient= new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDataase= mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDataase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
            _environment = environment;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var value = _mapper.Map<House>(createHouseDto);
            var savedFiles = new List<string>();

            try
            {
                value.ImageUrls = await SaveImagesAsync(createHouseDto.Images, savedFiles);
                await _houseCollection.InsertOneAsync(value);
            }
            catch
            {
                DeleteFiles(savedFiles);
                throw;
            }

        }

        public async Task DeleteHouseAsync(string id)
        {
           await _houseCollection.DeleteOneAsync(x=>x.HouseId==id);

        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var values = await _houseCollection.Find(x=>true).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(values);
        }
        public async Task<List<ResultHouseDto>> GetActiveHousesAsync()
        {
            var values = await _houseCollection
                .Find(x => x.IsActive)
                .ToListAsync();

            return _mapper.Map<List<ResultHouseDto>>(values);
        }


        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
           var value =  await _houseCollection.Find(x=>x.HouseId==id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);
        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
           var value = _mapper.Map<House>(updateHouseDto);
            await _houseCollection.FindOneAndReplaceAsync(x=>x.HouseId==value.HouseId,value);

        }

        private async Task<List<string>> SaveImagesAsync(List<IFormFile>? images, List<string> savedFiles)
        {
            var urls = new List<string>();
            if (images == null || images.Count == 0)
            {
                return urls;
            }

            var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;
            var folder = Path.Combine(webRoot, "images", "houses");
            Directory.CreateDirectory(folder);

            foreach (var file in images)
            {
                if (file == null || file.Length == 0)
                {
                    continue;
                }

                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!AllowedImageExtensions.Contains(extension))
                {
                    throw new InvalidOperationException($"Desteklenmeyen görsel formatı: {extension}");
                }

                var fileName = $"{Guid.NewGuid():N}{extension}";
                var fullPath = Path.Combine(folder, fileName);

                await using (var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    savedFiles.Add(fullPath);
                    await file.CopyToAsync(stream);
                }

                urls.Add($"/{HouseImageFolder}/{fileName}");
            }

            return urls;
        }

        private static void DeleteFiles(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }


    }
}
