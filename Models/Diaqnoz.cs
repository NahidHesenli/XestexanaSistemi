using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Diaqnoz
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? DiaqnozAdi { get; set; }
        public DateTime? DiaqnozQoyulmaTarixi { get; set; }
        public string? DiaqnozTeseviri { get; set; }
        public int XesteId { get; set; }
        public Xeste? Xeste { get; set; }
        public int HekimId { get; set; }
        public Hekim? Hekim { get; set; }
    }
}
