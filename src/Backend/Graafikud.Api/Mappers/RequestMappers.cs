using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Request;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Mappers
{
    public static class RequestMappers
    {
        public static RequestDto ToRequestDto(this Request r) => new()
        {
            Id = r.Id,
            EstablishmentId = r.EstablishmentId,
            RequesterId = r.RequesterId,
            Type = r.Type,
            Status = r.Status,
            CreatedAt = r.CreatedAt,
            StartDateTime = r.StartDateTime,
            EndDateTime = r.EndDateTime,
            ShiftId = r.ShiftId,
            Reason = r.Reason,
            ManagerComment = r.ManagerComment,
            ProcessedAt = r.ProcessedAt
        };

        public static Request ToRequestFromCreate(this CreateRequestDto dto) => new()
        {
            EstablishmentId = dto.EstablishmentId,
            RequesterId = dto.RequesterId,
            Type = dto.Type,
            Status = RequestStatus.Pending,
            StartDateTime = dto.StartDateTime,
            EndDateTime = dto.EndDateTime,
            ShiftId = dto.ShiftId,
            Reason = dto.Reason
        };
    }
}
