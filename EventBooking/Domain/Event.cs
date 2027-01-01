namespace EventBooking.Domain;

public class Event
{
    public Guid Id { get; init; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }

    public Event(string title, DateTime startAt, DateTime endAt, string? description = null)
    {
        ValidateEndTime(startAt, endAt);

        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        StartAt = startAt;
        EndAt = endAt;
    }

    public void Update(string title, string? description, DateTime startAt, DateTime endAt)
    {
        ValidateEndTime(startAt, endAt);

        Title = title;
        Description = description;
        StartAt = startAt;
        EndAt = endAt;
    }

    private static void ValidateEndTime(DateTime startAt, DateTime endAt)
    {
        if (endAt > startAt)
            return;
        throw new ArgumentException("Дата окончания должна быть позже даты начала.", nameof(endAt));
    }
}
