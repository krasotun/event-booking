using EventBooking.Domain;

namespace EventBooking.Application.Interfaces;

public interface IEventService
{
    Event Create(string title, string? description, DateTime startAt, DateTime endAt);
    void Update(Guid id, string title, string? description, DateTime startAt, DateTime endAt);
    Event GetById(Guid id);
}
