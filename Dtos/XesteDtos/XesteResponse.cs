using XestexanaSistemi.Dtos.DiaqnozDtos;
using XestexanaSistemi.Dtos.LaboratoriyaDtos;
using XestexanaSistemi.Dtos.QebulDtos;
using XestexanaSistemi.Dtos.ReseptDtos;
using XestexanaSistemi.Dtos.YatisDtos;

namespace XestexanaSistemi.Dtos.XesteDtos
{
    public class XesteResponse
    {
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public string? Cins { get; set; }
        public string? Telefon { get; set; }
        public string? Unvan { get; set; }
        public List<QebulResponse>? Qebullar { get; set; }
        public List<YatisResponse>? Yatislar { get; set; }
        public List<ReseptResponse>? Reseptler { get; set; }
        public List<LaboratoriyaResponse>? LaboratoriyaNeticeleri { get; set; }
        public List<DiaqnozResponse>? Diaqnozlar { get; set; }
    }
}
