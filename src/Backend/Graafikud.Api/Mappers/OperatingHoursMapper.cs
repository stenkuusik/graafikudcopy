using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.OperatingHours;

namespace Graafikud.Api.Mappers
{
    public static class OperatingHoursMapper
    {
        public static OperatingHoursDto ToOperatingHoursDto(this OperatingHours operatingHoursModel)
        {
            return new OperatingHoursDto
            {
                Id = operatingHoursModel.Id,
                EstablishmentId = operatingHoursModel.EstablishmentId,
                DayOfWeek = operatingHoursModel.DayOfWeek,
                OpeningTime = operatingHoursModel.OpeningTime,
                ClosingTime = operatingHoursModel.ClosingTime,
                IsClosed = operatingHoursModel.IsClosed
            };
        }

        public static OperatingHours ToOperatingHoursFromCreate(this CreateOperatingHoursDto dto, int establishmentId)
        {
            return new OperatingHours
            {
                EstablishmentId = establishmentId,
                DayOfWeek = dto.DayOfWeek,
                OpeningTime = dto.OpeningTime,
                ClosingTime = dto.ClosingTime,
                IsClosed = dto.IsClosed
            };
        }

        public static OperatingHours ToOperatingHoursFromUpdate(this UpdateOperatingHoursDto dto)
        {
            return new OperatingHours
            {
                DayOfWeek = dto.DayOfWeek,
                OpeningTime = dto.OpeningTime,
                ClosingTime = dto.ClosingTime,
                IsClosed = dto.IsClosed
            };
        }
    }
}