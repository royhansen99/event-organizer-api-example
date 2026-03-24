using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace EventOrganizerApi.Models;

public enum SubmissionPaymentStatus { Paid, Refunded50, Refunded100 }

public class Submission : BaseEntity
{
    public SubmissionPaymentStatus? PaymentStatus;

    public int UserId { get; set; }

    [JsonIgnore]
    public User User { get; set; } = null!;

    public int EventId { get; set; }

    [JsonIgnore]
    public Event Event { get; set; } = null!;

    public ICollection<SubmissionInput> SubmissionInputs { get; set; } = new List<SubmissionInput>();

    public ICollection<SubmissionOption> SubmissionOptions { get; set; } = new List<SubmissionOption>();

    // Yes, in a large system, methods like this could be placed in
    // a SubmissionRepository layer, outside of Entities, to keep Entities clean.
    public void OptionsAttemptReserve(AppDb db)
    {
        // #### CONCURRENCY ####
        //
        // If available slots, change status for chosen SubmissionOptions
        // to be 'Accepted'.
        //
        // The reason for this large raw sql-statement is to maintain
        // atomicity by having sqlite use native locking to prevent
        // concurrent sessions from grabbing the last remaining free slot.
        // By having sqlite handle everything, this process is also much faster
        // than going back and forth between sqlite and entity framework.
        //
        // Writes in sqlite are atomic, but we need to use a transaction with "BEGIN IMMEDIATE;"
        // and "COMMIT;", to grab a lock before we do "WITH" selections, to prevent concurrent
        // sessions from doing these selections at the same time before the UPDATE is finished.
        // This lock does not affect concurrent requests that only do a read on the database.
        //
        // FYI: I handcrafted the sql-statement, not AI-generated.

        // Dynamically get table-names for entities, to tie the raw query a little
        // bit closer to entity types.
        // We could also dynamically get column names, but I dont feel like doing it right now
        // because it would add a lot of noise.
        var tableNames = new {
            EventOptions =
                db.Model.FindEntityType(typeof(EventOption))!.GetTableName()!,

            SubmissionOptions =
                db.Model.FindEntityType(typeof(SubmissionOption))!.GetTableName()!
        };

        #pragma warning disable EF1002
        db.Database.ExecuteSqlRaw($@"
            BEGIN IMMEDIATE;
            WITH
                /* Select chosen EventOptions for this individual Submission */
                s AS (
                    SELECT Id, EventOptionId
                    FROM {tableNames.SubmissionOptions}
                    WHERE SubmissionId = {{0}} 
                ),
                /* Select a count of all accepted Submissions for each EventOption
                   that was chosen. */
                counts AS (
                    SELECT EventOptionId, count(*) as Used 
                    FROM {tableNames.SubmissionOptions}
                    WHERE Status = 'Accepted'
                    AND EventOptionId IN (
                        SELECT EventOptionId FROM s
                        )
                    GROUP BY EventOptionId
                ),
                /* Select EventOptions and join counts to generate a remaining count.
                   Slots will default to a large number when it is set to null,
                   because that means there is no limit. */
                optsWithRemaining AS (
                SELECT Id,
                    (COALESCE(Slots, 99999999) - COALESCE(counts.Used, 0)) as Remaining
                FROM {tableNames.EventOptions}
                LEFT JOIN counts
                    ON Id = counts.EventOptionId
                WHERE
                    Id IN (
                    SELECT EventOptionId
                    FROM s 
                    )
                ),
                /* Select all options that can be updated to 'Accepted' */
                optsToUpdate AS (
                SELECT SubmissionOptions.Id 
                FROM {tableNames.SubmissionOptions}
                JOIN optsWithRemaining as o
                    ON EventOptionId = o.Id
                WHERE {tableNames.SubmissionOptions}.Id IN (SELECT Id FROM s)
                    AND Status = 'Waiting'
                    AND o.Remaining > 0 
                )
            /* Update status to 'Accepted' */
            UPDATE SubmissionOptions
            SET Status = 'Accepted'
            WHERE Id IN optsToUpdate;
            COMMIT;
        ", Id);
        #pragma warning restore EF1002

        // Reload SubmissionOptions from database to reflect the Status-change.
        db.Entry(this).Collection(s => s.SubmissionOptions).Load();

        // Hard-set entity-property to the reloaded values.
        this.SubmissionOptions = [..db.SubmissionOptions
            .AsNoTracking()
            .Where(s => s.SubmissionId == Id)];
    }
}