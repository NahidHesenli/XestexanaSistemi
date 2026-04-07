using XestexanaSistemi.Dtos.SobeDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class SobeMapper
    {
        public static Sobe toSobeRequest(this Sobe sobe)
        {
            return new Sobe
            {
                SobeAdi = sobe.SobeAdi,
                Mertebe = sobe.Mertebe,
                Sobe_Telefon = sobe.Sobe_Telefon,
            };
        }
        public static SobeResponse toSobeResponse(this Sobe sobe)
        {
            return new SobeResponse
            {
                Id = sobe.Id,
                SobeAdi = sobe.SobeAdi,
                Mertebe = sobe.Mertebe,
                Sobe_Telefon = sobe.Sobe_Telefon,
                Hekimler = sobe.Hekimler.Select(h => h.toHekimResponse()).ToList()
            };
        }
         public static void toSobeUpdate(this SobeUpdate req, Sobe sobe)
        {
            sobe.SobeAdi = req.SobeAdi;
            sobe.Mertebe = req.Mertebe;
            sobe.Sobe_Telefon = req.Sobe_Telefon;
        }
    }
}
