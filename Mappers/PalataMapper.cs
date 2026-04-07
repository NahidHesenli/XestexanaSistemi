using XestexanaSistemi.Dtos.PalataDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class PalataMapper
    {
        public static Palata toPalataRequest(this PalataRequest palata)
        {
            return new Palata
            {
                PalataNovu=palata.PalataNovu,
                Tutum=palata.Tutum,
                Status=palata.Status,
            };
        }
        public static PalataResponse toPalataResponse(this Palata palata)
        {
            return new PalataResponse
            {
                PalataNomresi = palata.PalataNomresi,
                Tutum = palata.Tutum,
                PalataNovu = palata.PalataNovu,
                Status = palata.Status,
                Yatislar = palata.Yatislar.Select(x => x.toYatisResponse()).ToList()
            };
        }
        public static void toPalataUpdate(this Palata palata,PalataUpdate update)
        {
            palata.PalataNovu = update.PalataNovu;
            palata.Tutum=update.Tutum;
            palata.Status=update.Status;
        }
    }
}
