using System.ComponentModel.DataAnnotations.Schema;

namespace EventOrganizerApi.Models;

public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}