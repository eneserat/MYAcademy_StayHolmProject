using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.RegionDtos
{
    public class UpdateRegionDto
    {
        [Required(ErrorMessage ="Bölge Id Zorunludur.")]
        public string RegionId { get; set; }
        [Required(ErrorMessage = "Bölge Adı Boş Olamaz")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Bölge Adı Uzunluğu 2-50 Karakter Arasında Olmalıdır.") ]
        public string RegionName { get; set; }
        [StringLength(200,ErrorMessage ="Bölge Açıklaması Maksimum 200 Karakter Uzunluğunda Olmalıdır")]
        public string? Description { get; set; }
        [Required(ErrorMessage ="Bölge Görseli Zorunludur.")]
        public string ImageUrl { get; set; }
        [Required(ErrorMessage ="Bölgeye En Az Bir Şehir Eklenmelidir.")]
        [MinLength(1,ErrorMessage ="Bölgeye En Az Bir Şehir Eklenmelidir.")]
        public List<string> Cities { get; set; }
        [Range(0,999,ErrorMessage ="Sıralama 0 ile 999 Arasında Olmalıdır.")]
        public int DisplayOrder { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
    }
}
