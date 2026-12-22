using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.CategoryDtos
{
    public class CreateCategoryDto
    {
       
        [Required(ErrorMessage = "Kategori Adı Zorunludur.")]
        [StringLength(50,MinimumLength =3, ErrorMessage = "Kategori Adı 3-50 karakter arasında olmalıdır.")]
        public string CategoryName { get; set; }
        [Required(ErrorMessage = "Kategori İkonu Zorunludur.")]
        public string CategoryIcon { get; set; }
        [Required(ErrorMessage = "YayınDurumu Zorunludur.")]
        public bool? IsActive { get; set; } = true;
    }
}
