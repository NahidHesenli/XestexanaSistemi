using XestexanaSistemi.Dtos.ReseptDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class ResepMapper
    {
        public static Resept toReseptRequest(this Resept resept)
        {
            return new Resept
            {
                YazilmaTarixi = resept.YazilmaTarixi,
                Notlar = resept.Notlar,
                XesteId = resept.XesteId,
                HekimId = resept.HekimId
            };
        }
        public static ReseptResponse toReseptResponse(this Resept resept)
        {
            return new ReseptResponse
            {
                Id = resept.Id,
                YazilmaTarixi = resept.YazilmaTarixi,
                Notlar = resept.Notlar,
                XesteId = resept.XesteId,
                HekimId = resept.HekimId
            };
        }
        public static void toUpdateResept(this Resept resept, ReseptUpdate update)
        {
            resept.YazilmaTarixi = update.YazilmaTarixi;
            resept.Notlar = update.Notlar;
            resept.XesteId = update.XesteId;
            resept.HekimId = update.HekimId;
        }
    }
}
