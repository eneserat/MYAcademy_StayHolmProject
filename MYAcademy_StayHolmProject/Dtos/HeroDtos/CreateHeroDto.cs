using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.CategoryDtos
{
    public class CreateHeroDto
    {
        [Required(ErrorMessage = "Hero başlığı zorunludur.")]
        [StringLength(100, MinimumLength = 3)]
        public string HeroTitle { get; set; }

        [Required(ErrorMessage = "Hero açıklaması zorunludur.")]
        [StringLength(500)]
        public string HeroDescription { get; set; }

        [Required(ErrorMessage = "Arka plan görseli zorunludur.")]
        public string HeroBackgroundImageUrl { get; set; }

        public string? HeroFeaturedHouseId { get; set; }
    }
}
