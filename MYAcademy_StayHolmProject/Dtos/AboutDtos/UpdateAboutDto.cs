namespace MYAcademy_StayHolmProject.Dtos.AboutDtos
{
    public class UpdateAboutDto
    {
        public string AboutId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }
}
