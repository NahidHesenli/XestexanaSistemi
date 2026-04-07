using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Palata
    {
        public int PalataNomresi { get; set; }
        public string? PalataNovu { get; set; }
        public int? Tutum { get; set; }
        public string? Status { get; set; } = "Bos";
        public List<Yatis>? Yatislar { get; set; }= new List<Yatis>();
    }
}
