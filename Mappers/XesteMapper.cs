using XestexanaSistemi.Dtos.XesteDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class XesteMapper
    {
        public static Xeste toXesteRequest(this XesteRequest req)
        {
            return new Xeste
            {
                Ad = req.Ad,
                Soyad = req.Soyad,
                Cins = req.Cins,
                Telefon = req.Telefon,
                Unvan = req.Unvan
            };
        }
        public static XesteResponse toXesteResponse(this Xeste xeste)
        {
            return new XesteResponse
            {
                Id = xeste.Id,
                Ad = xeste.Ad,
                Soyad = xeste.Soyad,
                Cins = xeste.Cins,
                Telefon = xeste.Telefon,
                Unvan = xeste.Unvan,
                Qebullar = xeste.Qebullar.Select(q => q.toQebulResponse()).ToList(),
                Yatislar = xeste.Yatislar.Select(y => y.toYatisResponse()).ToList(),
                Reseptler = xeste.Reseptler.Select(r => r.toReseptResponse()).ToList(),
                LaboratoriyaNeticeleri = xeste.LaboratoriyaNeticeleri.Select(l => l.toLaboratoriyaResponse()).ToList(),
                Diaqnozlar = xeste.Diaqnozlar.Select(d => d.toDiaqnozResponse()).ToList()
            };
        }
        public static void toXesteUpdate(this XesteUpdate req, Xeste xeste)
        {
            xeste.Ad = req.Ad;
            xeste.Soyad = req.Soyad;
            xeste.Cins = req.Cins;
            xeste.Telefon = req.Telefon;
            xeste.Unvan = req.Unvan;
        }
    }
}
