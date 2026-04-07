using XestexanaSistemi.Models;

namespace XestexanaSistemi.Dtos.QebulDtos
{
    public class QebulResponse
    {
        public int Id { get; set; }
        public DateTime? QebulTarixi { get; set; }
        public string? Status { get; set; }
        public string? Aciqlama { get; set; }
        public int Xeste_Id { get; set; }
        public int Hekim_Id { get; set; }
    }
}
