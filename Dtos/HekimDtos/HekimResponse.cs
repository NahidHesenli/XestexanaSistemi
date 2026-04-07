using XestexanaSistemi.Dtos.DiaqnozDtos;
using XestexanaSistemi.Dtos.LaboratoriyaDtos;
using XestexanaSistemi.Dtos.QebulDtos;
using XestexanaSistemi.Dtos.ReseptDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.HekimDtos
{
    public class HekimResponse
    {
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public string? Ixtisas { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public DateTime? IseBaslamaTarixi { get; set; }
        public int SobeId { get; set; }
        public List<QebulResponse>? Qebullar { get; set; }
        public List<ReseptResponse>? Reseptler { get; set; }
        public List<DiaqnozResponse>? Diaqnozlar { get; set; }
        public List<LaboratoriyaResponse>? LaboratoriyaNeticeleri { get; set; }
    }
}
