using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Resept
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime? YazilmaTarixi { get; set; }
        public string? Notlar { get; set; }
        public int XesteId { get; set; }
        public Xeste? Xeste { get; set; }
        public int HekimId { get; set; }
        public Hekim? Hekim { get; set; }
    }
}
