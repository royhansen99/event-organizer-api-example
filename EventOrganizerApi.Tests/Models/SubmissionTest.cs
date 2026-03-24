using EventOrganizerApi.Seeders;
using EventOrganizerApi.Models;

namespace EventOrganizerApi.Tests.Models;

public class SubmissionTest(TestContext context) : IClassFixture<TestContext>
{
    [Fact]
    public void OptionsAttemptReserveTest()
    {
        var db = context.db;

        var event_ = db.Events.First();
        var submissions = event_.Submissions;

        // Assert that there is 3 slots in total on the first EventOption for the event.
        Assert.Equal(3, event_.EventOptions.First().Slots);

        SubmissionSeeder.Seed(db, event_.Id);
        SubmissionSeeder.Seed(db, event_.Id);
        SubmissionSeeder.Seed(db, event_.Id);
        SubmissionSeeder.Seed(db, event_.Id);

        // Assert that we have 4 submissions after seeding.
        Assert.Equal(4, submissions.Count);

        // Loop through submissions and attempt to reserve slots.
        foreach(var s in submissions) s.OptionsAttemptReserve(db);

        // Assert that the first 3 Submissions has Accepted status on their SubmissionOption,
        // and the last (4th) Submission has Waiting status, since there is only 3 slots available
        // on the EventOption.
        for(var i = 0; i < submissions.Count; i++)
            Assert.Equal(
                i < 3 ? SubmissionOptionStatus.Accepted : SubmissionOptionStatus.Waiting,
                submissions.ElementAt(i).SubmissionOptions.First().Status
            );
    }
}