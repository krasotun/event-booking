using EventBooking.Domain;

namespace EventBooking.Application.Interfaces;

public interface IEventRepository
{
    IReadOnlyCollection<Event> GetAll();
    Event? GetById(Guid id);
    Event Add(string title, string? description, DateTime startAt, DateTime endAt);
    bool Delete(Guid id);
}
