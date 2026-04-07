using XestexanaSistemi.Dtos.HekimDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class HekimMapper
    {
        public static Hekim toHekimRequest(this HekimRequest request)
        {
            return new Hekim
            {
                Ad = request.Ad,
                Soyad = request.Soyad,
                Ixtisas = request.Ixtisas,
                Telefon= request.Telefon,
                Email = request.Email,
                IseBaslamaTarixi = request.IseBaslamaTarixi,
                SobeId = request.SobeId,
            };
        }
        public static HekimResponse toHekimResponse(this Hekim hekim)
        {
            return new HekimResponse
            {
                Id = hekim.Id,
                Ad = hekim.Ad,
                Soyad = hekim.Soyad,
                Ixtisas = hekim.Ixtisas,
                Telefon = hekim.Telefon,
                Email = hekim.Email,
                IseBaslamaTarixi = hekim.IseBaslamaTarixi,
                SobeId = hekim.SobeId,
                Qebullar = hekim.Qebullar.Select(q => q.toQebulResponse()).ToList(),
                Reseptler = hekim.Reseptler.Select(r => r.toReseptResponse()).ToList(),
                Diaqnozlar = hekim.Diaqnozlar.Select(d => d.toDiaqnozResponse()).ToList(),
                LaboratoriyaNeticeleri = hekim.LaboratoriyaNeticeleri.Select(l => l.toLaboratoriyaResponse()).ToList(),
            };
        }
        public static void toHekimUpdate(this HekimUpdate request, Hekim hekim)
        {
            hekim.Ad = request.Ad;
            hekim.Soyad = request.Soyad;
            hekim.Ixtisas = request.Ixtisas;
            hekim.Telefon = request.Telefon;
            hekim.Email = request.Email;
            hekim.IseBaslamaTarixi = request.IseBaslamaTarixi;
            hekim.SobeId = request.SobeId;
        }
    }
}
