using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.SignalR;

namespace EventOrganizerApi.Requests;

public class SubmissionInputRequest
{
    [MaxLength(255)]
    public string? Value { get; set; }

    [Required]
    public required int EventInputId { get; set; }

    public int? EventInputOptionId { get; set; }
}

public class SubmissionOptionRequest
{
    [Required]
    public required int EventOptionId { get; set; }
}

public class SubmissionRequest
{
    [Required]
    public required UserRequest User { get; set; }

    [Required]
    public required List<SubmissionInputRequest> SubmissionInputs { get; set; } = [];

    [Required]
    [MaxLength(3, ErrorMessage = "More than 3 SubmissionOptions is not allowed.")]
    public required List<SubmissionOptionRequest> SubmissionOptions { get; set; } = [];
}

/*
public class SubmissionValidator
{
    [Required(AllowEmptyStrings = false)]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Required]
    [MaxLength(255)]
    public required string Description { get; set; }

    [Required]
    public required decimal Price { get; set; }

    [Required]
    public required DateTimeOffset StartAt { get; set; }

    [Required]
    public required DateTimeOffset EndAt { get; set; }
}*/