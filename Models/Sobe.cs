using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Sobe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? SobeAdi { get; set; }
        public int? Mertebe { get; set; }
        public string? Sobe_Telefon { get; set; }
        public List<Hekim> Hekimler { get; set; }= new List<Hekim>();
    }
}
