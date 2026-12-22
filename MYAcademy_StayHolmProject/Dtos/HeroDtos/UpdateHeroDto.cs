using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.HeroDtos
{
    public class UpdateHeroDto
    {
        [Required(ErrorMessage = "Hero ID zorunludur.")]
        public string HeroId { get; set; }

        [Required(ErrorMessage = "Hero başlığı zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Başlık 3 ile 100 karakter arasında olmalıdır.")]
        public string HeroTitle { get; set; }

        [Required(ErrorMessage = "Hero açıklaması zorunludur.")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string HeroDescription { get; set; }

        [Required(ErrorMessage = "Hero arka plan görseli zorunludur.")]
        public string HeroBackgroundImageUrl { get; set; }

        public string? HeroFeaturedHouseId { get; set; }

        public bool IsActive { get; set; }
    }
}
