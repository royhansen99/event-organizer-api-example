using System.ComponentModel.DataAnnotations;

namespace EventOrganizerApi.Requests;

public class UserRequest
{
    [MaxLength(100)]
    public string? Company { get; set; }

    [Required(AllowEmptyStrings = false)]
    [MaxLength(50)]
    [MinLength(1)]
    public required string FirstName { get; set; }

    [Required(AllowEmptyStrings = false)]
    [MaxLength(50)]
    [MinLength(1)]
    public required string LastName { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(50)]
    [MinLength(1)]
    public required string Email { get; set; }

    [Required]
    [Phone]
    [MaxLength(20)]
    [MinLength(1)]
    public required string Phone { get; set; }
}