using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Dtos.HouseDtos;
using MYAcademy_StayHolmProject.Services.Abstract;
using Microsoft.AspNetCore.Http;


namespace MYAcademy_StayHolmProject.Controllers
{
    public class HouseController : Controller
    {
        private const int MaxImageCount = 20;

        private static readonly Dictionary<string, string[]> AllowedImageTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = new[] { "image/jpeg", "image/pjpeg" },
            [".jpeg"] = new[] { "image/jpeg", "image/pjpeg" },
            [".png"] = new[] { "image/png" },
            [".webp"] = new[] { "image/webp" }
        };

        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;

        public HouseController(IHouseService houseService, ICategoryService categoryService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesAsync();


            return View(values);
        }
        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

            return View();
        }
        [HttpPost]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue, ValueLengthLimit = int.MaxValue)]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            ValidateImages(createHouseDto.Images);

            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.Categories = categories.Where(c => c.IsActive).ToList();
                return View(createHouseDto);

            }


            await _houseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction("HouseList");
        }

        private void ValidateImages(List<IFormFile>? images)
        {
            var key = nameof(CreateHouseDto.Images);
            ModelState.Remove(key);

            var files = images?.Where(f => f != null).ToList() ?? new List<IFormFile>();

            if (files.Count == 0)
            {
                ModelState.AddModelError(key, "En az bir görsel seçmelisiniz.");
                return;
            }

            if (files.Count > MaxImageCount)
            {
                ModelState.AddModelError(key, $"En fazla {MaxImageCount} görsel yükleyebilirsiniz. Seçilen görsel sayısı: {files.Count}.");
            }

            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file.FileName);
                var extension = Path.GetExtension(file.FileName);

                if (file.Length == 0)
                {
                    ModelState.AddModelError(key, $"\"{fileName}\" dosyası boş.");
                    continue;
                }

                if (string.IsNullOrEmpty(extension) || !AllowedImageTypes.TryGetValue(extension, out var allowedContentTypes))
                {
                    ModelState.AddModelError(key, $"\"{fileName}\" desteklenmiyor. Yalnızca JPG, JPEG, PNG ve WebP dosyaları yüklenebilir.");
                    continue;
                }

                var contentType = file.ContentType ?? string.Empty;
                var contentTypeOk = string.IsNullOrWhiteSpace(contentType)
                    || contentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase)
                    || allowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase);

                if (!contentTypeOk || !HasValidImageSignature(file, extension))
                {
                    ModelState.AddModelError(key, $"\"{fileName}\" geçerli bir JPG, JPEG, PNG veya WebP görseli değil.");
                }
            }
        }

        private static bool HasValidImageSignature(IFormFile file, string extension)
        {
            var header = new byte[12];
            int read;

            try
            {
                using var stream = file.OpenReadStream();
                read = 0;
                while (read < header.Length)
                {
                    var n = stream.Read(header, read, header.Length - read);
                    if (n == 0) break;
                    read += n;
                }
            }
            catch
            {
                return false;
            }

            switch (extension.ToLowerInvariant())
            {
                case ".jpg":
                case ".jpeg":
                    return read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                case ".png":
                    return read >= 8
                        && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                        && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
                case ".webp":
                    return read >= 12
                        && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                        && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;
                default:
                    return false;
            }

           
        }
        [HttpPost]
       
        public async Task<IActionResult> DeleteHouse(string id)
        {
            await _houseService.DeleteHouseAsync(id);
            return RedirectToAction("HouseList");
        }

        [HttpGet]
        public async Task<IActionResult>UpdateHouse(string id)
        {
            var value = await _houseService.GetByIdHouseAsync(id);
            if (value==null)
            {
                return NotFound();

            }
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories=categories.Where(x=>x.IsActive).ToList();
            var updateHouseDto = new UpdateHouseDto
            {
                HouseId = value.HouseId,
                Title = value.Title,
                Description = value.Description,
                City = value.City,
                District = value.District,
                CategoryId = value.CategoryId, 
                PricePerNight = value.PricePerNight,
                GuestCapacity = value.GuestCapacity,
                BedroomCount = value.BedroomCount,
                BathroomCount = value.BathroomCount,
                Rating = value.Rating,
                ReviewCount = value.ReviewCount,
                Amenities = value.Amenities,
                ImageUrls = value.ImageUrls,
                IsFeatured = value.IsFeatured,
                IsActive = value.IsActive,
                CreatedDate = value.CreatedDate
            };
            return View(updateHouseDto);

        }
        [HttpPost]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

                return View(updateHouseDto);
            }

            await _houseService.UpdateHouseAsync(updateHouseDto);

            return RedirectToAction("HouseList");
        }
    }
}
