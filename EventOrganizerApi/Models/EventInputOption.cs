using System.Text.Json.Serialization;

namespace EventOrganizerApi.Models;

public class EventInputOption : BaseEntity
{
    public required string Name { get; set; }

    public int EventInputId { get; set; }

    [JsonIgnore]
    public EventInput EventInput { get; set; } = null!;

    [JsonIgnore]
    public ICollection<SubmissionInput> SubmissionInputs { get; } = new List<SubmissionInput>();

    [JsonIgnore]
    public ICollection<Submission> Submissions => SubmissionInputs.Select(i => i.Submission).ToList();
}