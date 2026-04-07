namespace XestexanaSistemi.Dtos.QebulDtos
{
    public class QebulUpdate
    {
        public string? Status { get; set; }
        public string? Aciqlama { get; set; }
        public DateTime? QebulTarixi { get; set; }
        public int Xeste_Id { get; set; }
        public int Hekim_Id { get; set; }
    }
}
