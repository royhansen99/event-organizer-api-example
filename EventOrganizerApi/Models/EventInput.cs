using System.Text.Json.Serialization;

namespace EventOrganizerApi.Models;

public enum EventInputType { Option, Text }

public class EventInput : BaseEntity
{
    public required string Name { get; set; }

    public required EventInputType Type { get; set; }

    public required bool Required { get; set; }

    public int EventId { get; set; }

    [JsonIgnore]
    public Event Event { get; set; } = null!;

    public ICollection<EventInputOption> EventInputOptions { get; set; } = new List<EventInputOption>();
}