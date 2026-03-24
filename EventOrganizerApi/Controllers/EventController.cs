using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using SQLitePCL;
using EventOrganizerApi.Models;

namespace EventOrganizerApi.Controllers;

public static class EventController
{
    public static void MapEventRoutes(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/events", GetEvents)
            .Produces<List<Event>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();

        var group = routes.MapGroup("/event")
            .RequireAuthorization();

        group.MapGet("/{eventId}/submissions", GetSubmissions)
            .Produces<List<Submission>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
            

        group.MapGet("/submission/{submissionId}", GetSubmission)
            .Produces<Submission>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
    }

    private static async Task<IResult> GetEvents(AppDb db)
    {
        return Results.Ok(
            db.Events
                .Include(e => e.EventInputs)
                    .ThenInclude(i => i.EventInputOptions)
                .Include(e => e.EventOptions)
                .Include(e => e.OptionCategories)
                .ToList()
        );
    }

    private static async Task<IResult> GetSubmissions(AppDb db, int eventId)
    {
        var event_ = db.Events.Find(eventId);

        if(event_ == null) return Results.NotFound();

        var submissions = db.Submissions.Where(s => s.EventId == eventId)
            .Include(s => s.SubmissionOptions)
            .Include(s => s.SubmissionInputs)
                .ThenInclude(i => i.EventInputOption);

        return Results.Ok(submissions);
    }

    private static async Task<IResult> GetSubmission(AppDb db, int submissionId)
    {
        var submission = db.Submissions
            .Include(s => s.SubmissionOptions)
            .Include(s => s.SubmissionInputs)
                .ThenInclude(i => i.EventInputOption)
            .FirstOrDefault(s => s.Id == submissionId);

        if(submission == null) return Results.NotFound();

        return Results.Ok(submission);
    }
}