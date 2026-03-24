using System.ComponentModel.DataAnnotations;

namespace EventOrganizerApi.Models;

public class User : BaseEntity
{
    public string? Company { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Email { get; set; }

    public required string Phone { get; set; }

    public ICollection<Submission> Submissions { get; } = new List<Submission>();
}