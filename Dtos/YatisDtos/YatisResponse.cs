namespace XestexanaSistemi.Dtos.YatisDtos
{
    public class YatisResponse
    {
        public int Id { get; set; }
        public DateTime GirisTarixi { get; set; }
        public DateTime? CixisTarixi { get; set; }
        public int XesteId { get; set; }
        public int PalataNomresi { get; set; }
    }
}
