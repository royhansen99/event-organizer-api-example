using System.Text.Json.Serialization;

namespace EventOrganizerApi.Models;

public class EventOption : BaseEntity
{
    public required string Name { get; set; }

    public DateTimeOffset? StartAt { get; set; }

    public DateTimeOffset? EndAt { get; set; }

    public int? Slots { get; set; }

    public int EventId { get; set; }

    [JsonIgnore]
    public Event Event { get; set; } = null!;

    public int EventOptionCategoryId { get; set; }

    [JsonIgnore]
    public EventOptionCategory EventOptionCategory { get; set; } = null!;

    [JsonIgnore]
    public ICollection<SubmissionOption> SubmissionOptions { get; } = new List<SubmissionOption>();

    [JsonIgnore]
    public ICollection<Submission> Submissions => SubmissionOptions.Select(i => i.Submission).ToList();
}