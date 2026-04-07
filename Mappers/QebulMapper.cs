using XestexanaSistemi.Dtos.QebulDtos;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Mappers
{
    public static class QebulMapper
    {
        public static Qebul toQebulRequest(this Qebul qebul)
        {
            return new Qebul
            {
                Status = qebul.Status,
                Aciqlama = qebul.Aciqlama,
                QebulTarixi=qebul.QebulTarixi,
                Xeste_Id=qebul.Xeste_Id,
                Hekim_Id=qebul.Hekim_Id,
            };
        }
        public static QebulResponse toQebulResponse(this Qebul qebul)
        {
            return new QebulResponse
            {
                Id= qebul.Id,
                QebulTarixi=qebul.QebulTarixi,
                Status= qebul.Status,
                Aciqlama= qebul.Aciqlama,
                Xeste_Id= qebul.Xeste_Id,
                Hekim_Id= qebul.Hekim_Id,
            };
        }
        public static void toQebulUpdate(this Qebul qebul,QebulUpdate update)
        {
            qebul.Status = update.Status;
            qebul.Aciqlama = update.Aciqlama;
            qebul.QebulTarixi = update.QebulTarixi;
            qebul.Xeste_Id = update.Xeste_Id;
            qebul.Hekim_Id = update.Hekim_Id;
        }
    }
}
