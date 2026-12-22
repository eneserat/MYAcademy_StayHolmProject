namespace MYAcademy_StayHolmProject.Dtos.HeroDtos
{
    public class ResultHeroDto
    {
        public string HeroId { get; set; }
        public string HeroTitle { get; set; }
        public string HeroDescription { get; set; }
        public string HeroBackgroundImageUrl { get; set; }
        public string? HeroFeaturedHouseId { get; set; }
        public bool IsActive { get; set; }
    }
}

