using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Bson;
using MYAcademy_StayHolmProject.Dtos.AboutDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class AboutService : IAboutService
    {
        private static readonly HashSet<string> AllowedImageExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

        private const string AboutImageFolder = "images/about";

        private readonly IMongoCollection<About> _aboutCollection;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;

        public AboutService(
            IOptions<DatabaseSettings> databaseSettings,
            IMapper mapper,
            IWebHostEnvironment environment)
        {
            var settings = databaseSettings.Value;

            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            _aboutCollection = database.GetCollection<About>("Abouts");

            _mapper = mapper;
            _environment = environment;
        }

        public async Task<ResultAboutDto> GetAboutAsync()
        {
            var about = await _aboutCollection
                .Find(_ => true)
                .FirstOrDefaultAsync();

            return _mapper.Map<ResultAboutDto>(about);
        }

        public async Task CreateAboutAsync(CreateAboutDto createAboutDto)
        {
            var existingAbout = await _aboutCollection
                .Find(_ => true)
                .FirstOrDefaultAsync();

            if (existingAbout != null)
                throw new InvalidOperationException("Hakkımızda kaydı zaten mevcut.");

            var about = _mapper.Map<About>(createAboutDto);
            var savedFiles = new List<string>();

            try
            {
                about.AboutId = ObjectId.GenerateNewId().ToString();
                about.ImageUrl = await SaveImageAsync(createAboutDto.ImageFile, savedFiles);
                about.IsActive = true;
                about.CreatedDate = DateTime.UtcNow;
                about.UpdatedDate = DateTime.UtcNow;

                await _aboutCollection.InsertOneAsync(about);
            }
            catch
            {
                DeleteFiles(savedFiles);
                throw;
            }
        }

        public async Task UpdateAboutAsync(UpdateAboutDto updateAboutDto)
        {
            var about = await _aboutCollection
                .Find(x => x.AboutId == updateAboutDto.AboutId)
                .FirstOrDefaultAsync();

            if (about == null)
                throw new KeyNotFoundException("Hakkımızda kaydı bulunamadı.");

            var savedFiles = new List<string>();
            var oldImageUrl = about.ImageUrl;

            try
            {
                about.Title = updateAboutDto.Title;
                about.Description = updateAboutDto.Description;
                about.IsActive = updateAboutDto.IsActive;
                about.UpdatedDate = DateTime.UtcNow;

                if (updateAboutDto.ImageFile != null &&
                    updateAboutDto.ImageFile.Length > 0)
                {
                    about.ImageUrl = await SaveImageAsync(
                        updateAboutDto.ImageFile,
                        savedFiles);
                }

                await _aboutCollection.ReplaceOneAsync(
                    x => x.AboutId == updateAboutDto.AboutId,
                    about);

                if (oldImageUrl != about.ImageUrl)
                    DeleteImage(oldImageUrl);
            }
            catch
            {
                DeleteFiles(savedFiles);
                throw;
            }
        }

        private async Task<string> SaveImageAsync(
            IFormFile? file,
            List<string> savedFiles)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            var extension = Path.GetExtension(file.FileName);

            if (!AllowedImageExtensions.Contains(extension))
                throw new InvalidOperationException("Desteklenmeyen görsel formatı.");

            var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;

            var folder = Path.Combine(webRoot, "images", "about");

            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(folder, fileName);

            await using (var stream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                savedFiles.Add(fullPath);
                await file.CopyToAsync(stream);
            }

            return $"/{AboutImageFolder}/{fileName}";
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            var fileName = Path.GetFileName(imageUrl);

            var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;

            var fullPath = Path.Combine(
                webRoot,
                "images",
                "about",
                fileName);

            DeleteFiles(new[] { fullPath });
        }

        private static void DeleteFiles(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                try
                {
                    if (File.Exists(path))
                        File.Delete(path);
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
