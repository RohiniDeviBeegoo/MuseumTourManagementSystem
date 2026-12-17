using System.ComponentModel;
using System.Globalization;
using Microsoft.SemanticKernel;
using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Core.Agent
{
    // MuseumPlugin holds the 3 read-only arms the AI agent can call
    // Each arm is marked with KernelFunction (Eissa, 2025; Microsoft, no date d)
    public class MuseumPlugin
    {
        private readonly TourManager _tourManager;
        private readonly Func<DateTime> _getNow; // the app passes DateTime.Now, tests pass a fixed time

        public MuseumPlugin(TourManager tourManager, Func<DateTime> getNow)
        {
            _tourManager = tourManager;
            _getNow = getNow;
        }

        // 1. find_tours: upcoming tours that match the visitor's filters
        [KernelFunction("find_tours")]
        [Description("Finds upcoming tours. Leave a filter empty to ignore it. Returns each tour's ID.")]
        public string FindTours(
            [Description("Day as yyyy-MM-dd")] string? day = null,
            [Description("Theme, e.g. Painting")] string? theme = null,
            [Description("Language, e.g. English")] string? language = null,
            [Description("Only step-free tours")] bool stepFreeOnly = false,
            [Description("Highest adult ticket price")] decimal? maxPrice = null)
        {
            DateTime now = _getNow();

            // Turn the day text into a date
            DateTime? dayDate = null;
            if (!string.IsNullOrWhiteSpace(day))
            {
                if (!DateTime.TryParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                {
                    return "Please give the day as yyyy-MM-dd.";
                }
                dayDate = parsed;
            }

            if (maxPrice != null && (maxPrice < 0 || maxPrice > 9999.99m))
            {
                return "Please enter a price between 0 and 9999.99.";
            }

            // Fix the spelling using every upcoming tour, then filter
            Tour[] upcoming = _tourManager.FilterTours(null, null, null, false, null, now);
            string? exactTheme = MatchSpelling(theme, upcoming, true);
            string? exactLanguage = MatchSpelling(language, upcoming, false);
            Tour[] matches = _tourManager.FilterTours(dayDate, exactTheme, exactLanguage, stepFreeOnly, maxPrice, now);

            if (matches.Length == 0)
            {
                return "No upcoming tours match those filters.";
            }

            string result = "";
            for (int i = 0; i < matches.Length; i++)
            {
                Tour t = matches[i];
                result = result + "ID " + t.TourId + ": " + t.Title
                    + ", " + t.StartTime.ToString("ddd dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                    + ", " + t.Theme + ", " + t.Language
                    + ", £" + t.Price.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", step-free: " + (t.StepFree ? "yes" : "no")
                    + ", " + PlacesText(t.PlacesLeft) + "\n";
            }
            return result;
        }

        // 2. tour_details: everything about one tour, including places left
        [KernelFunction("tour_details")]
        [Description("Gives the details of one tour, including its status and places left")]
        public string TourDetails([Description("The tour's ID")] int tourId)
        {
            Tour t;
            try
            {
                t = _tourManager.GetTour(tourId);
            }
            catch (KeyNotFoundException)
            {
                return "No tour with that ID.";
            }

            string status = t.Status;
            if (t.Status == "Scheduled" && t.StartTime <= _getNow())
            {
                status = "Scheduled (has started)";
            }

            return "ID " + t.TourId + ": " + t.Title
                + ", status: " + status
                + ", starts " + t.StartTime.ToString("ddd dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                + ", " + t.DurationMinutes + " minutes"
                + ", " + t.Theme + ", " + t.Language
                + ", £" + t.Price.ToString("0.00", CultureInfo.InvariantCulture)
                + ", step-free: " + (t.StepFree ? "yes" : "no")
                + ", " + t.PlacesLeft + " of " + t.Capacity + " places left";
        }

        // 3. price_quote: a price for a set of tickets (a quote only, nothing is booked)
        [KernelFunction("price_quote")]
        [Description("Works out the total price for a set of tickets on one tour. It is only a quote and books nothing.")]
        public string PriceQuote(
            [Description("The tour's ID")] int tourId,
            [Description("Number of adult tickets")] int adults = 0,
            [Description("Number of child tickets")] int children = 0,
            [Description("Number of student tickets")] int students = 0,
            [Description("Number of senior tickets")] int seniors = 0)
        {
            // Refuse bad ticket numbers (CalculateTotalPrice does not check them)
            if (adults < 0 || children < 0 || students < 0 || seniors < 0)
            {
                return "Ticket numbers cannot be negative.";
            }
            if (adults + children + students + seniors == 0)
            {
                return "Please ask for at least one ticket.";
            }

            Tour t;
            try
            {
                t = _tourManager.GetTour(tourId);
            }
            catch (KeyNotFoundException)
            {
                return "No tour with that ID.";
            }

            if (t.Status != "Scheduled")
            {
                return "Tour is cancelled.";
            }
            if (t.StartTime <= _getNow())
            {
                return "Tour has already started.";
            }
            int places = adults + children + students + seniors;
            if (places > t.PlacesLeft)
            {
                return "Only " + PlacesText(t.PlacesLeft) + ".";
            }

            // Put the ticket numbers in a Booking, because that is what CalculateTotalPrice takes
            Booking b = new Booking
            {
                Adults = adults,
                Children = children,
                Students = students,
                Seniors = seniors
            };
            decimal total = _tourManager.CalculateTotalPrice(b, t.Price);

            return "Quote for " + t.Title + ": £" + total.ToString("0.00", CultureInfo.InvariantCulture)
                + " (status: " + t.Status + ", " + PlacesText(t.PlacesLeft) + ")."
                + " This is only a quote; book through the booking form.";
        }


        // Finds the real spelling of a theme or language, ignoring capitals ("english", "English")
        private static string? MatchSpelling(string? wanted, Tour[] tours, bool isTheme)
        {
            if (string.IsNullOrWhiteSpace(wanted))
            {
                return null; // filter not used
            }

            for (int i = 0; i < tours.Length; i++)
            {
                string value = isTheme ? tours[i].Theme : tours[i].Language;
                if (string.Equals(value, wanted.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return value;
                }
            }

            return wanted; // no match, so FilterTours will find nothing, which is correct
        }

        // "1 place left" or "5 places left"
        private static string PlacesText(int places)
        {
            return places + (places == 1 ? " place left" : " places left");
        }

    }
}
