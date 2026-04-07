using XestexanaSistemi.Dtos.LaboratoriyaDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class LaboratoriyaMapper
    {
        public static Laboratoriya toLaboratoriyaRequest(this LaboratoriyaRequest request)
        {
            return new Laboratoriya
            {
                ElanTarixi = request.ElanTarixi,
                Netice = request.Netice,
                XesteId = request.XesteId,
                HekimId = request.HekimId
            };
        }
        public static LaboratoriyaResponse toLaboratoriyaResponse(this Laboratoriya laboratoriya)
        {
            return new LaboratoriyaResponse
            {
                Id = laboratoriya.Id,
                ElanTarixi = laboratoriya.ElanTarixi,
                Netice = laboratoriya.Netice,
                XesteId = laboratoriya.XesteId,
                HekimId = laboratoriya.HekimId
            };
        }
        public static void toUpdateLaboratoriya(this Laboratoriya laboratoriya, LaboratoriyaUpdate request)
        {
            laboratoriya.ElanTarixi = request.ElanTarixi;
            laboratoriya.Netice = request.Netice;
            laboratoriya.XesteId = request.XesteId;
            laboratoriya.HekimId = request.HekimId;
        }
    }
}
