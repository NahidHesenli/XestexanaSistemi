using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.DiaqnozDtos
{
    public class DiaqnozRequest
    {
        public string? DiaqnozAdi { get; set; }
        public DateTime? DiaqnozQoyulmaTarixi { get; set; }
        public string? DiaqnozTeseviri { get; set; }
        public int XesteId { get; set; }
        public int HekimId { get; set; }
    }
}
