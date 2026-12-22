using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.ReservationDtos
{
    public class CreateReservationDto
    {
        [Required(ErrorMessage = "Ev Numarası Zorunludur.")]
        public string HouseId { get; set; } 
       
        [Required(ErrorMessage = "Giriş Tarihi Zorunludur.")]
        public DateTime CheckInDate { get; set; }
        [Required(ErrorMessage = "Çıkış Tarihi Zorunludur.")]
        public DateTime CheckOutDate { get; set; }
        [Range(1, 10, ErrorMessage = "Misafir sayısı 1 ile 10 arasında olmalıdır.")] /* Range attribute ile misafir sayısının 1 ile 10 arasında olmasını sağlıyoruz. */
        public int GuestCount { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
