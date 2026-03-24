using Microsoft.AspNetCore.Mvc;
using EventOrganizerApi.Requests;
using EventOrganizerApi.Models;

namespace EventOrganizerApi.Validators;

public static class SubmissionValidator
{
    public static IResult? Validate(Event event_, SubmissionRequest submission)
    {
        {
            int? firstDuplicateInput = submission.SubmissionInputs
                .CountBy(s => s.EventInputId)
                .Where(c => c.Value > 1)
                .Select(c => c.Value)
                .FirstOrDefault();

            if(firstDuplicateInput != 0)
                return Results.Problem(
                    $"SubmissionInput - EventInputId appears more than once: {firstDuplicateInput}",
                    null,
                    StatusCodes.Status400BadRequest,
                    "SubmissionInput.duplicate"
                );
        }
            
        {
            int firstDuplicateOption = submission.SubmissionOptions
                .CountBy(s => s.EventOptionId)
                .Where(c => c.Value > 1)
                .Select(c => c.Value)
                .FirstOrDefault();

            if(firstDuplicateOption != 0)
                return Results.Problem(
                    $"SubmissionOption - EventOptionId appears more than once: {firstDuplicateOption}",
                    null,
                    StatusCodes.Status400BadRequest,
                    "SubmissionOption.duplicate"
                );
        }

        foreach(var submissionInput in submission.SubmissionInputs)
        {   
            var input = event_.EventInputs.FirstOrDefault(x => x.Id == submissionInput.EventInputId);

            if(input == null)
                return Results.Problem(
                    $"SubmissionInput - Invalid EventInputId: {submissionInput.EventInputId}",
                    null,
                    StatusCodes.Status400BadRequest,
                    "SubmissionInput.invalid"
                );

            if(input.Type == EventInputType.Option) {
                var option = submissionInput.EventInputOptionId == null ? null :
                    input.EventInputOptions.FirstOrDefault(x => x.Id == submissionInput.EventInputOptionId);

                if(option == null)
                    return Results.Problem(
                        $"SubmissionInput - Invalid or missing EventInputOptionId: {submissionInput.EventInputOptionId}",
                        null,
                        StatusCodes.Status400BadRequest,
                        "SubmissionInput.invalid"
                    );

                if(submissionInput.Value != null)
                    return Results.Problem(
                        $"SubmissionInput - Value must be null for inputs with options",
                        null,
                        StatusCodes.Status400BadRequest,
                        "SubmissionInput.invalid"
                    );
            } else if(input.Type == EventInputType.Text && input.Required && (submissionInput.Value == "" || submissionInput.Value == null)) {
                return Results.Problem(
                    $"SubmissionInput - Value is required and must not be empty",
                    null,
                    StatusCodes.Status400BadRequest,
                    "SubmissionInput.invalid"
                );
            }
        }

        {
            string[] missingInputs = [
                ..event_.EventInputs.Where(
                    e => e.Required &&
                    submission.SubmissionInputs.Select(
                        s => s.EventInputId
                    ).Contains(e.Id) == false
                ).Select(i => i.Id.ToString())
            ];

            if(missingInputs.Length > 0)
                return Results.Problem(
                    $"SubmissionInput - Required inputs with Id's are missing: {String.Join(", ", missingInputs)}",
                    null,
                    StatusCodes.Status400BadRequest,
                    "SubmissionInput.missing"
                );
        }

        foreach(var submissionOption in submission.SubmissionOptions)
        {
            var option = event_.EventOptions.FirstOrDefault(x => x.Id == submissionOption.EventOptionId);

            if(option == null)
                return Results.Problem(
                    $"SubmissionOption - Invalid EventOptionId: {submissionOption.EventOptionId}",
                    null,
                    StatusCodes.Status400BadRequest,
                    "SubmissionOption.invalid"
                );
        }

        {
            var optionIds = submission.SubmissionOptions.Select(o => o.EventOptionId).ToArray();

            var categoryCounts = event_.EventOptions
                .Where(o => optionIds.Contains(o.Id))
                .CountBy(o => o.EventOptionCategoryId)
                .Select(x => new {
                    Id = x.Key,
                    Count = x.Value
                }).ToList();

            var categoryIds = categoryCounts.Select(c => c.Id).ToArray();

            var missingCategories = event_.OptionCategories
                .Where(c => !categoryIds.Contains(c.Id))
                .Select(c => new { c.Id, Count = 0 })
                .ToList();

            categoryCounts.AddRange(missingCategories);

            var categories = event_.OptionCategories
                .Join(
                    categoryCounts,
                    category => category.Id,
                    counts => counts.Id,
                    (category, counts) => new { category, counts }
                ).ToList();

            foreach(var i in categories)
            {
                var (min, max) = (i.category.SelectionMin, i.category.SelectionMax);

                if(min != null && i.counts.Count < min)
                    return Results.Problem(
                        $"EventOptionCategory has less selections than minimum allowed, Id: {i.category.Id}",
                        null,
                        StatusCodes.Status400BadRequest,
                        "SubmissionOption.lessThanMin"
                    );
                else if(max != null && i.counts.Count > max)
                    return Results.Problem(
                        $"EventOptionCategory has more selections than maximum allowed, Id: {i.category.Id}",
                        null,
                        StatusCodes.Status400BadRequest,
                        "SubmissionOption.greaterThanMax"
                        );
            }
        }

        return null;
    }
}