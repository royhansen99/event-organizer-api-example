using EventOrganizerApi.Models;
using EventOrganizerApi.Requests;
using Microsoft.EntityFrameworkCore;

namespace EventOrganizerApi.Services;

public class SubmissionService(AppDb db)
{
    public async Task<Submission> CreateSubmission(Event event_, SubmissionRequest submission)
    {
        User user = new() {
            FirstName = submission.User.FirstName,
            LastName = submission.User.LastName,
            Email = submission.User.Email,
            Phone = submission.User.Phone
        };

        var existingUser = await db.Users.FirstOrDefaultAsync(u => u.Email == submission.User.Email);

        if(existingUser != null)
        {
            db.Entry(existingUser).CurrentValues.SetValues(
                new {
                    submission.User.FirstName,
                    submission.User.LastName,
                    submission.User.Phone
                }
            );
        }

        var newSubmission = new Submission
        {
            User = existingUser != null ? existingUser : user,
            SubmissionInputs = [..submission.SubmissionInputs
                .Select(x => new SubmissionInput
                {
                    EventInputId = x.EventInputId,
                    EventInputOptionId = x.EventInputOptionId,
                    Value = x.Value
                })],
            SubmissionOptions = [..submission.SubmissionOptions
                .Select(x => new SubmissionOption
                {
                    Status = SubmissionOptionStatus.Waiting,
                    EventOptionId = x.EventOptionId
                })],
        };

        event_.Submissions.Add(newSubmission);

        db.SaveChanges();

        newSubmission.OptionsAttemptReserve(db);

        return newSubmission;
    }
}