using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.LaboratoriyaDtos
{
    public class LaboratoriyaRequest
    {
        public DateTime? ElanTarixi { get; set; }
        public string? Netice { get; set; }
        public int XesteId { get; set; }
        public int HekimId { get; set; }
    }
}
