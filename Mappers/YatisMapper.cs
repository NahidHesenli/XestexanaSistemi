using XestexanaSistemi.Dtos.YatisDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class YatisMapper
    {
        public static Yatis toYatisRequest(this YatisRequest request)
        {
            return new Yatis
            {
                GirisTarixi = request.GirisTarixi,
                CixisTarixi = request.CixisTarixi,
                XesteId = request.XesteId,
                PalataNomresi = request.PalataNomresi
            };
        }
        public static YatisResponse toYatisResponse(this Yatis yatis)
        {
            return new YatisResponse
            {
                Id = yatis.Id,
                GirisTarixi = yatis.GirisTarixi,
                CixisTarixi = yatis.CixisTarixi,
                XesteId = yatis.XesteId,
                PalataNomresi = yatis.PalataNomresi
            };
        }
        public static void toYatisUpdate(this YatisUpdate update, Yatis yatis)
        {
            yatis.GirisTarixi = update.GirisTarixi;
            yatis.CixisTarixi = update.CixisTarixi;
            yatis.XesteId = update.XesteId;
            yatis.PalataNomresi = update.PalataNomresi;
        }
    }
}
