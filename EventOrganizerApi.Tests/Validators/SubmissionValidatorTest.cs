using EventOrganizerApi.Models;
using EventOrganizerApi.Requests;
using EventOrganizerApi.Tests;
using EventOrganizerApi.Validators;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualBasic;

namespace EventOrganizerApi.Tests.Validators;

public class SubmissionValidatorTest(TestContext context) : IClassFixture<TestContext>
{
    private readonly UserRequest user = new() {
        FirstName = "John",
        LastName = "Doe",
        Email = "john@example.com",
        Phone = "12345678"
    };

    [Fact]
    public void Valid()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 1 }
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }   
                ]
            }
        );

        Assert.Null(validate);
    }

    [Fact]
    public void ValidTextInput()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 1 },
                    new() { EventInputId = 2, Value = "Found you on Google!" }
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }   
                ]
            }
        );

        Assert.Null(validate);
    }

    [Fact]
    public void InvalidInputId()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 400, EventInputOptionId = 1 } // Invalid 400
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }   
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionInput.invalid",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }

    [Fact]
    public void InvalidInputValue()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    // "Value" should be null since this is an option-input
                    new() { EventInputId = 1, EventInputOptionId = 1, Value = "invalid" }
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }   
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionInput.invalid",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }

    [Fact]
    public void MissingInputId()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    // Input with Id "1" is required, but we provided an empty list to provoke an error.
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }   
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionInput.missing",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }

    [Fact]
    public void InvalidInputOptionId()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 300 } // Invalid 300
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }   
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionInput.invalid",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }

    [Fact]
    public void InvalidDuplicateInputId()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 1 }, // Duplicate
                    new() { EventInputId = 1, EventInputOptionId = 1 } // Duplicate
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }   
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionInput.duplicate",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }

    [Fact]
    public void InvalidOptionId()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 1 },
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 400 } // This Id is invalid.
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionOption.invalid",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }

    [Fact]
    public void InvalidDuplicateOptionId()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 1 },
                ],
                SubmissionOptions = [
                    new() { EventOptionId = 1 }, // Duplicate
                    new() { EventOptionId = 1 } // Duplicate
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionOption.duplicate",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }

    [Fact]
    public void InvalidMinOneOptionRequired()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 1 }
                ],
                SubmissionOptions = [
                    // One option-category requires at least one option to be present/chosen. 
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionOption.lessThanMin",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }


    [Fact]
    public void InvalidMaxTwoOptionsAllowed()
    {
        var validate = SubmissionValidator.Validate(
            context.db.Events.First(),
            new()
            {
                User = user,
                SubmissionInputs = [
                    new() { EventInputId = 1, EventInputOptionId = 1 }
                ],
                SubmissionOptions = [
                    // Chosen options exceed the maximum of 2 allowed.
                    new() { EventOptionId = 1 },
                    new() { EventOptionId = 2 },
                    new() { EventOptionId = 3 } 
                ]
            }
        );

        Assert.IsType<ProblemHttpResult>(validate);
        Assert.Equal(
            "SubmissionOption.greaterThanMax",
            ((ProblemHttpResult)validate).ProblemDetails.Title
        );
    }
}