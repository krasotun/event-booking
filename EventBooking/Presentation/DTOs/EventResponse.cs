using System.ComponentModel.DataAnnotations;

namespace EventBooking.Presentation.DTOs;

public record EventResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; }
    public string? Description { get; init; }
    public DateTime StartAt { get; init; }
    public DateTime EndAt { get; init; }
};
