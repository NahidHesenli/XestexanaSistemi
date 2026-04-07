using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.LaboratoriyaDtos
{
    public class LaboratoriyaResponse
    {
        public int Id { get; set; }
        public DateTime? ElanTarixi { get; set; }
        public string? Netice { get; set; }
        public int XesteId { get; set; }
        public int HekimId { get; set; }
    }
}
