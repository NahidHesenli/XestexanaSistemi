using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.ReseptDtos
{
    public class ReseptRequest
    {
        public DateTime? YazilmaTarixi { get; set; }
        public string? Notlar { get; set; }
        public int XesteId { get; set; }
        public int HekimId { get; set; }
    }
}
