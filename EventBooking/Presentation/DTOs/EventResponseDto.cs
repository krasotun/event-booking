using System.ComponentModel.DataAnnotations;
using EventBooking.Domain;

namespace EventBooking.Presentation.DTOs;

public record EventResponseDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime StartAt,
    DateTime EndAt
)
{
    public static EventResponseDto From(Event entity) =>
        new(entity.Id, entity.Title, entity.Description, entity.StartAt, entity.EndAt);
};
