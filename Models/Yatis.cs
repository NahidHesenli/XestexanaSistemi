using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Yatis
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime GirisTarixi { get; set; }= DateTime.UtcNow;
        public DateTime? CixisTarixi { get; set; }
        public int XesteId { get; set; }
        public Xeste? Xeste { get; set; }
        public int PalataNomresi { get; set; }
        public Palata? Palata { get; set; }
    }
}
