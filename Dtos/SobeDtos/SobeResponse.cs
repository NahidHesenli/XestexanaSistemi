using XestexanaSistemi.Models;
using XestexanaSistemi.Dtos.HekimDtos;

namespace XestexanaSistemi.Dtos.SobeDtos
{
    public class SobeResponse
    {
        public int Id { get; set; }
        public string? SobeAdi { get; set; }
        public int? Mertebe { get; set; }
        public string? Sobe_Telefon { get; set; }
        public List<HekimResponse> Hekimler { get; set; } = new List<HekimResponse>();
    }
}
