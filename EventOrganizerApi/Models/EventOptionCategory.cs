using System.Text.Json.Serialization;

namespace EventOrganizerApi.Models;

public class EventOptionCategory : BaseEntity
{
    public required string Name { get; set; }

    // Kan brukes til å skille mellom forskjellige typer aktiviteter,
    // som f.eks "workshops", "food", "lectures". I Frontend kan det
    // brukes for å velge ikon f.eks.
    public required string Type { get; set; }

    public int? SelectionMax { get; set; }

    public int? SelectionMin { get; set; }

    public int EventId { get; set; }

    [JsonIgnore]
    public Event Event { get; set; } = null!;

    [JsonIgnore]
    public ICollection<EventOption> EventOptions { get; set; } = new List<EventOption>();
}