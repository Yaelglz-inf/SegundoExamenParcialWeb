namespace EventosAPI.Domain.Entities;

public class Event
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<TicketZone> Zones { get; set; } = new();
}
