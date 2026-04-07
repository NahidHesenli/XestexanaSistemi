using XestexanaSistemi.Dtos.YatisDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.PalataDtos
{
    public class PalataRequest
    {
        public string? PalataNovu { get; set; }
        public int? Tutum { get; set; }
        public string? Status { get; set; }
    }
}
