using System.ComponentModel.DataAnnotations;

namespace XestexanaSistemi.Dtos.XesteDtos
{
    public class XesteRequest
    {
        [Required(ErrorMessage = "Ad daxil edin")]
        public string? Ad { get; set; }
        [Required(ErrorMessage = "Soyad daxil edin")]
        public string? Soyad { get; set; }
        [Required(ErrorMessage = "Cins daxil edin")]
        public string? Cins { get; set; }
        [Required(ErrorMessage = "Telefon nomresi daxil edin")]
        public string? Telefon { get; set; }
        public string? Unvan { get; set; }
    }
}
