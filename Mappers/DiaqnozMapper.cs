using XestexanaSistemi.Dtos.DiaqnozDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class DiaqnozMapper
    {
        public static Diaqnoz toDiaqnoz(this DiaqnozRequest request)
        {
            return new Diaqnoz
            {
                DiaqnozAdi = request.DiaqnozAdi,
                DiaqnozQoyulmaTarixi = request.DiaqnozQoyulmaTarixi,
                DiaqnozTeseviri = request.DiaqnozTeseviri,
                XesteId = request.XesteId,
                HekimId = request.HekimId
            };
        }
        public static DiaqnozResponse toDiaqnozResponse(this Diaqnoz diaqnoz)
        {
            return new DiaqnozResponse
            {
                Id = diaqnoz.Id,
                DiaqnozAdi = diaqnoz.DiaqnozAdi,
                DiaqnozQoyulmaTarixi = diaqnoz.DiaqnozQoyulmaTarixi,
                DiaqnozTeseviri = diaqnoz.DiaqnozTeseviri,
                XesteId = diaqnoz.XesteId,
                HekimId = diaqnoz.HekimId
            };
        }
        public static void toUpdateDiaqnoz(this Diaqnoz diaqnoz, DiaqnozRequest request)
        {
            diaqnoz.DiaqnozAdi = request.DiaqnozAdi;
            diaqnoz.DiaqnozQoyulmaTarixi = request.DiaqnozQoyulmaTarixi;
            diaqnoz.DiaqnozTeseviri = request.DiaqnozTeseviri;
            diaqnoz.XesteId = request.XesteId;
            diaqnoz.HekimId = request.HekimId;
        }
    }
}
