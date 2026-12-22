using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.AppUserDtos
{
    public class UpdateAppUserDto
    {
        public string Id { get; set; }
        [Required(ErrorMessage = "İsim alanı zorunludur.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Soyisim alanı zorunludur.")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Email alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
   
    }
}
