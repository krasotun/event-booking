using System.ComponentModel.DataAnnotations;

namespace EventBooking.Presentation.DTOs;

public record EventRequestDto
{
    [Required]
    public required string Title { get; init; }
    public string? Description { get; init; }

    public required DateTime StartAt { get; init; }

    public required DateTime EndAt { get; init; }
};
