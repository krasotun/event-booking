using EventBooking.Domain;

namespace EventBooking.Application.Interfaces;

public interface IEventRepository
{
    Event Add(string title, string? description, DateTime startAt, DateTime endAt);
    Event? GetById(Guid id);
}
