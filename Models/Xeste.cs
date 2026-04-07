using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XestexanaSistemi.Models
{
    public class Xeste
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "Ad daxil edin")]
        public string? Ad { get; set; }
        [Required(ErrorMessage = "Soyad daxil edin")]
        public string? Soyad { get; set; }
        [Required(ErrorMessage = "Cins daxil edin")]
        public string? Cins { get; set; }
        [Required(ErrorMessage = "Telefon nomresi daxil edin")]
        public string? Telefon { get; set; }
        public string? Unvan { get; set; }
        public List<Qebul> Qebullar { get; set; }= new List<Qebul>();
        public List<Yatis> Yatislar { get; set; }= new List<Yatis>();
        public List<Resept> Reseptler { get; set; }= new List<Resept>();
        public List<Laboratoriya> LaboratoriyaNeticeleri { get; set; }= new List<Laboratoriya>();
        public List<Diaqnoz> Diaqnozlar { get; set; }= new List<Diaqnoz>();
    }
}
