using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.AppUserDtos
{
    public class CreateAppUserDto
    {
       
  
        [Required(ErrorMessage = "İsim alanı zorunludur.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Soyisim alanı zorunludur.")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Email alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Şifre alanı 5-20 karakter arasında olmalıdır.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{5,20}$", ErrorMessage = "Şifre en az bir büyük harf, bir küçük harf, bir rakam ve bir özel karakter içermelidir.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Şifre tekrar alanı zorunludur.")]
        [Compare("Password", ErrorMessage = "Şifreler uyuşmuyor.")]
        public string ConfirmPassword { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? ProfileImageUrl { get; set; }

        public bool IsActive { get; set; }
            
    }
}
