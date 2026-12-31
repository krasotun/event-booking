using EventBooking.Domain;

namespace EventBooking.Application.Interfaces;

public interface IEventRepository
{
    Event Create(string title, string description, DateTime startAt, DateTime endAt);
}
