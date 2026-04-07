using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Hekim
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public string? Ixtisas { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public DateTime? IseBaslamaTarixi { get; set; }
        public int SobeId { get; set; }
        public Sobe? Sobe { get; set; }
        public List<Qebul> Qebullar { get; set; }= new List<Qebul>();
        public List<Resept> Reseptler { get; set; }= new List<Resept>();
        public List<Diaqnoz> Diaqnozlar { get; set; }= new List<Diaqnoz>();
        public List<Laboratoriya> LaboratoriyaNeticeleri { get; set; }= new List<Laboratoriya>();
    }
}
