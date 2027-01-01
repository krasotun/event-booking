using System.Collections.Concurrent;
using EventBooking.Application.Interfaces;
using EventBooking.Domain;

namespace EventBooking.Infrastructure;

public class EventRepository : IEventRepository
{
    private readonly ConcurrentDictionary<Guid, Event> _events = [];

    public IReadOnlyCollection<Event> GetAll() => [.. _events.Values];

    public Event? GetById(Guid id) => _events.GetValueOrDefault(id);

    public Event Add(string title, string? description, DateTime startAt, DateTime endAt)
    {
        var newEvent = new Event(title, startAt, endAt, description);

        if (!_events.TryAdd(newEvent.Id, newEvent))
        {
            throw new InvalidOperationException(
                "Мероприятие с таким идентификатором уже существует."
            );
        }

        return newEvent;
    }

    public bool Delete(Guid id) => _events.TryRemove(id, out _);
}
