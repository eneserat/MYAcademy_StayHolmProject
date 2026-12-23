using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.AppUserDtos
{
    public class RegisterDto
    {
        [Required(ErrorMessage="Ad Alanı Zorunludur.")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Soyad Alanı Zorunludur.")]
        public string Surname { get; set; }
        [Required(ErrorMessage ="E-Posta Alanı Zorunludur")]
        [EmailAddress(ErrorMessage ="Lütfen Geçerli Bir E-Posta Adresi Giriniz.")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Şifre Alanı Zorunludur")]
        [MinLength(8,ErrorMessage ="Şifre En Az 8 Karakter Olmalıdır")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
