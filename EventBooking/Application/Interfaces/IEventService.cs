using EventBooking.Domain;

namespace EventBooking.Application.Interfaces;

public interface IEventService
{
    IReadOnlyCollection<Event> GetAll();
    Event GetById(Guid id);
    Event Create(string title, string? description, DateTime startAt, DateTime endAt);
    void Update(Guid id, string title, string? description, DateTime startAt, DateTime endAt);
    void Delete(Guid id);
}
