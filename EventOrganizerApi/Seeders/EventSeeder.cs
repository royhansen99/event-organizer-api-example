using Microsoft.EntityFrameworkCore;
using EventOrganizerApi.Models;

namespace EventOrganizerApi.Seeders;

public static class EventSeeder
{
    public static void Seed(AppDb db, DateTimeOffset? eventDate)
    {
        // Remove all events
        db.Set<Event>().ExecuteDelete();

        var eventDate_ = eventDate ?? DateTimeOffset.Now.AddDays(10);

        var category = new EventOptionCategory
        {
            Name = "Workshops",
            Type = "Workshop",
            SelectionMax = 2,
            SelectionMin = 1
        };

        var event_ = new Event {
            Name = "A SaS conference",
            Description = "This is a conference for SaS entrepreneurs.",
            Price = 1000,
            StartAt = eventDate_,
            EndAt = eventDate_,
            OptionCategories = [category],
            EventOptions = [
                new () {
                    Name = "Business workshop",
                    EventOptionCategory = category,
                    Slots = 3
                },
                new () {
                    Name = "Hackaton workshop",
                    EventOptionCategory = category,
                    Slots = 3
                },
                new () {
                    Name = "Marketing workshop",
                    EventOptionCategory = category,
                    Slots = 3
                }
            ],
            EventInputs = [
                new() {
                    Name = "Diet",
                    Type = EventInputType.Option,
                    Required = true,
                    EventInputOptions = [
                        new() {
                            Name = "Beef"
                        },
                        new() {
                            Name = "Fish"
                        },
                        new() {
                            Name = "Vegetarian"
                        }
                    ],
                },
                new() {
                    Name = "Where did you hear about us?",
                    Type = EventInputType.Text,
                    Required = false
                }
            ]
        };

        db.Events.Add(event_);

        db.SaveChanges();
    }
}