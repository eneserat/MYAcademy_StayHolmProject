using System.Text.RegularExpressions;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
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

        public async Task<List<ResultHouseDto>> SearchHousesAsync(HouseSearchDto search, IEnumerable<string> unavailableHouseIds)
        {
            var builder = Builders<House>.Filter;
            var filter = builder.Eq(x => x.IsActive, true) & builder.Gte(x => x.GuestCapacity, search.TotalGuests);

            var location = search.City?.Trim();
            if (!string.IsNullOrEmpty(location))
            {
                var pattern = new BsonRegularExpression(Regex.Escape(location), "i");
                filter &= builder.Or(builder.Regex(x => x.City, pattern), builder.Regex(x => x.District, pattern));
            }

            var excludedIds = (unavailableHouseIds ?? Enumerable.Empty<string>())
                .Where(id => ObjectId.TryParse(id, out _))
                .Distinct()
                .ToList();

            if (excludedIds.Count > 0)
            {
                filter &= builder.Nin(x => x.HouseId, excludedIds);
            }

            var values = await _houseCollection
                .Find(filter)
                .SortByDescending(x => x.IsFeatured)
                .ThenByDescending(x => x.Rating)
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
            var existingHouse = await _houseCollection
                .Find(x => x.HouseId == updateHouseDto.HouseId)
                .FirstOrDefaultAsync();

            if (existingHouse == null)
            {
                throw new InvalidOperationException("Güncellenecek konaklama ilanı bulunamadı.");
            }

            var existingImages = existingHouse.ImageUrls;

            _mapper.Map(updateHouseDto, existingHouse);

            if (updateHouseDto.ImageUrls == null || updateHouseDto.ImageUrls.Count == 0)
            {
                existingHouse.ImageUrls = existingImages;
            }

            await _houseCollection.ReplaceOneAsync(
                x => x.HouseId == existingHouse.HouseId,
                existingHouse
            );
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

        public Task<List<ResultHouseDto>> GetFeaturedHousesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
