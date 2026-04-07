using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Qebul
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime? QebulTarixi { get; set; }
        public string? Status { get; set; } ="Qeyri Aktiv";
        public string? Aciqlama { get; set; }
        public int Xeste_Id { get; set; }
        public Xeste? Xeste { get; set; }
        public int Hekim_Id { get; set; }
        public Hekim? Hekim { get; set; }
    }
}
