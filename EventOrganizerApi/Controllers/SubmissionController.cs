using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using EventOrganizerApi.Models;
using EventOrganizerApi.Requests;
using EventOrganizerApi.Validators;
using EventOrganizerApi.Services;

namespace EventOrganizerApi.Controllers;

public static class SubmissionController
{
    public static void MapSubmissionRoutes(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/submission/{eventId}", CreateSubmission)
            .Produces<Submission>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem();

        routes.MapGet("/submission/{eventId}", GetEvent)
            .Produces<Submission>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetEvent(int eventId, AppDb db)
    {
        var event_ = await db.Events
            .Include(e => e.EventInputs) // eager load relationship
                .ThenInclude(i => i.EventInputOptions) // eager load sub-relationship
            .Include(e => e.OptionCategories) // eager load relationship
            .Include(e => e.EventOptions) // eager load relationship
            .FirstOrDefaultAsync(e => e.Id == eventId);

        return event_ != null ? Results.Ok(event_) : Results.NotFound();
    }

    private static async Task<IResult> CreateSubmission(SubmissionRequest submission, AppDb db, int eventId, SubmissionService submissionService)
    {
        var event_ = await db.Events
            .Include(e => e.EventInputs)
                .ThenInclude(i => i.EventInputOptions)
            .Include(e => e.EventOptions)
            .Include(e => e.OptionCategories)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if(event_ == null) return Results.Problem($"SubmissionInput - Invalid eventId: {eventId}", null, StatusCodes.Status400BadRequest);

        var validate = SubmissionValidator.Validate(event_, submission);

        if(validate != null) return validate;

        var create = await submissionService.CreateSubmission(event_, submission);

        return Results.Ok(create);
    }
}