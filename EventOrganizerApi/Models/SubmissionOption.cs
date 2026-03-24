using System.Text.Json.Serialization;

namespace EventOrganizerApi.Models;

public enum SubmissionOptionStatus { Waiting, Accepted, Cancelled }

public class SubmissionOption : BaseEntity
{
    public required SubmissionOptionStatus Status { get; set; }

    public int SubmissionId { get; set; }

    [JsonIgnore]
    public Submission Submission { get; set; } = null!;

    public int EventOptionId { get; set; }

    public EventOption EventOption { get; set; } = null!;
}