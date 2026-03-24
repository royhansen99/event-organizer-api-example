using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventOrganizerApi.Models;

public class Event : BaseEntity
{
    public required string Name { get; set; }

    public required string Description { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public required decimal Price { get; set; }

    public required DateTimeOffset StartAt { get; set; }

    public required DateTimeOffset EndAt { get; set; }

    public ICollection<EventInput> EventInputs { get; set; } = new List<EventInput>();

    public ICollection<EventOptionCategory> OptionCategories { get; set; } = new List<EventOptionCategory>();

    public ICollection<EventOption> EventOptions { get; set; } = new List<EventOption>();

    [JsonIgnore]
    public ICollection<Submission> Submissions { get; } = new List<Submission>();
}