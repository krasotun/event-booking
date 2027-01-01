using EventBooking.Application.Interfaces;
using EventBooking.Domain;

namespace EventBooking.Application.Services;

public class EventService(IEventRepository eventRepository) : IEventService
{
    public IReadOnlyCollection<Event> GetAll() => eventRepository.GetAll();

    public Event GetById(Guid id) =>
        eventRepository.GetById(id) ?? throw new KeyNotFoundException("Мероприятие не найдено.");

    public Event Create(string title, string? description, DateTime startAt, DateTime endAt) =>
        eventRepository.Add(title, description, startAt, endAt);

    public void Update(Guid id, string title, string? description, DateTime startAt, DateTime endAt)
    {
        var existingEvent = GetById(id);

        existingEvent.Update(title, description, startAt, endAt);
    }

    public void Delete(Guid id)
    {
        if (!eventRepository.Delete(id))
        {
            throw new KeyNotFoundException("Мероприятие не найдено.");
        }
    }
}
