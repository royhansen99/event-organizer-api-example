using Microsoft.EntityFrameworkCore;
using EventOrganizerApi.Models;

namespace EventOrganizerApi.Seeders;

public static class SubmissionSeeder
{
    public static void Seed(AppDb db, int eventId)
    {
        Event event_ = db.Events.First(e => e.Id == eventId);

        var user = new User {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Phone = "12345678"
        };

        var submission = new Submission
        {
            User = user,
            SubmissionInputs = [
                new() {
                    EventInput = event_.EventInputs.First(),
                    EventInputOption =
                        event_.EventInputs.First().EventInputOptions.First()
                }
            ],
            SubmissionOptions = [
                new() {
                    Status = SubmissionOptionStatus.Waiting,
                    EventOption = event_.EventOptions.First()
                }
            ]
        };

        event_.Submissions.Add(submission);

        db.SaveChanges();
    }
}