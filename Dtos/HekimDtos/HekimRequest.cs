using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.HekimDtos
{
    public class HekimRequest
    {
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public string? Ixtisas { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public DateTime? IseBaslamaTarixi { get; set; }
        public int SobeId { get; set; }
    }
}
