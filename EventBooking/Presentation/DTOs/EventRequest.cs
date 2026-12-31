using System.ComponentModel.DataAnnotations;

namespace EventBooking.Presentation.DTOs;

public record EventRequest
{
    [Required]
    public string Title { get; init; }
    public string? Description { get; init; }

    [Required]
    public DateTime StartAt { get; init; }

    [Required]
    public DateTime EndAt { get; init; }
};
