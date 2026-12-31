using EventBooking.Application.Interfaces;
using EventBooking.Domain;

namespace EventBooking.Infrastructure;

public class EventRepository : IEventRepository
{
    private readonly Dictionary<Guid, Event> _events = [];

    public Event Add(string title, string description, DateTime startAt, DateTime endAt)
    {
        var newEvent = new Event(title, startAt, endAt, description);

        _events.Add(newEvent.Id, newEvent);

        return newEvent;
    }

    public Event? GetById(Guid id) => _events.GetValueOrDefault(id);
}
