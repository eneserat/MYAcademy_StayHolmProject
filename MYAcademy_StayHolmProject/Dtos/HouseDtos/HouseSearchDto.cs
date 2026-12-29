using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayHolmProject.Dtos.HouseDtos
{
    public class HouseSearchDto : IValidatableObject
    {
        private const int MaxNights = 90;

        [StringLength(100, ErrorMessage = "Konum en fazla 100 karakter olabilir.")]
        public string? City { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CheckIn { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CheckOut { get; set; }

        [Range(1, 16, ErrorMessage = "Yetişkin sayısı 1 ile 16 arasında olmalıdır.")]
        public int Guests { get; set; } = 1;

        [Range(0, 10, ErrorMessage = "Çocuk sayısı 0 ile 10 arasında olmalıdır.")]
        public int Children { get; set; }

        public int TotalGuests => Guests + Children;

        public bool HasDates => CheckIn.HasValue && CheckOut.HasValue;

        public int Nights => HasDates ? Math.Max(0, (CheckOut!.Value.Date - CheckIn!.Value.Date).Days) : 0;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckIn.HasValue != CheckOut.HasValue)
            {
                yield return new ValidationResult(
                    "Tarihe göre arama yapmak için giriş ve çıkış tarihlerinin ikisini de seçin.",
                    new[] { CheckIn.HasValue ? nameof(CheckOut) : nameof(CheckIn) });
            }

            if (CheckIn.HasValue && CheckIn.Value.Date < DateTime.Today)
            {
                yield return new ValidationResult("Giriş tarihi bugünden önce olamaz.", new[] { nameof(CheckIn) });
            }

            if (HasDates)
            {
                var nights = (CheckOut!.Value.Date - CheckIn!.Value.Date).Days;

                if (nights <= 0)
                {
                    yield return new ValidationResult("Çıkış tarihi giriş tarihinden sonra olmalıdır.", new[] { nameof(CheckOut) });
                }
                else if (nights > MaxNights)
                {
                    yield return new ValidationResult($"En fazla {MaxNights} gecelik konaklama aranabilir.", new[] { nameof(CheckOut) });
                }
            }
        }
    }
}
