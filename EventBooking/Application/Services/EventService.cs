using EventBooking.Application.Interfaces;
using EventBooking.Domain;

namespace EventBooking.Application.Services;

public class EventService(IEventRepository eventRepository) : IEventService
{
    public Event Create(string title, string? description, DateTime startAt, DateTime endAt) =>
        eventRepository.Add(title, description, startAt, endAt);

    public Event? GetById(Guid id) => eventRepository.GetById(id);
}
