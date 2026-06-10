namespace EventosAPI.Domain.Entities;

public class TicketZone
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public string Name { get; set; } = string.Empty;
}