using System.Text.Json.Serialization;

namespace EventOrganizerApi.Models;

public class SubmissionInput : BaseEntity
{
    public string? Value { get; set; }
    
    public int SubmissionId { get; set; }

    [JsonIgnore]
    public Submission Submission { get; set; } = null!;

    public int EventInputId { get; set; }

    [JsonIgnore]
    public EventInput EventInput { get; set; } = null!;

    [JsonIgnore]
    public int? EventInputOptionId { get; set; }

    public EventInputOption EventInputOption { get; set; } = null!;
}