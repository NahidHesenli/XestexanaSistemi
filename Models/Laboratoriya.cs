using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Laboratoriya
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime? ElanTarixi { get; set; }
        public string? Netice { get; set; }
        public int XesteId { get; set; }
        public Xeste? Xeste { get; set; }
        public int HekimId { get; set; }
        public Hekim? Hekim { get; set; }
    }
}
