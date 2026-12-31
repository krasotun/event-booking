using EventBooking.Application.Interfaces;
using EventBooking.Domain;

namespace EventBooking.Application.Services;

public class EventService(IEventRepository eventRepository) : IEventService
{
    public Event Create(string title, string description, DateTime startAt, DateTime endAt)
    {
        return eventRepository.Create(title, description, startAt, endAt);
    }
}
