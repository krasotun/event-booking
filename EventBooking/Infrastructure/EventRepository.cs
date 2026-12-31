using EventBooking.Application.Interfaces;
using EventBooking.Domain;

namespace EventBooking.Infrastructure;

public class EventRepository : IEventRepository
{
    private readonly Dictionary<Guid, Event> events = [];

    public Event Create(string title, string description, DateTime startAt, DateTime endAt)
    {
        var newEvent = new Event(title, startAt, endAt, description);

        events.Add(newEvent.Id, newEvent);

        return newEvent;
    }
}
