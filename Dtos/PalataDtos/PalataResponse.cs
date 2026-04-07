using System.ComponentModel.DataAnnotations;
using XestexanaSistemi.Dtos.YatisDtos;

namespace XestexanaSistemi.Dtos.PalataDtos
{
    public class PalataResponse
    {
        public int PalataNomresi { get; set; }
        public string? PalataNovu { get; set; }
        public int? Tutum { get; set; }
        public string? Status { get; set; }
        public List<YatisResponse>? Yatislar { get; set; }
    }
}
