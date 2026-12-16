using System.Globalization;
using MuseumTourManagement.Core.Agent;
using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Tests.Fakes;

namespace MuseumTourManagement.Tests;

// The arms are tested with fake data and no Gemini call, written with MSTest (Microsoft, 2025a)
[TestClass]
public sealed class MuseumPluginTests
{
    // Fake tour database, new for every test
    private FakeTourData _tourData = null!;

    // Fake booking database, new for every test
    private FakeBookingData _bookingData = null!;

    // The class under test, built with fakes
    private TourManager _manager = null!;

    // Fixed "now" so time rules give the same result every run
    private static readonly DateTime Now = new DateTime(2026, 12, 1, 10, 0, 0);

    // The plugin under test, built with the fixed now
    private MuseumPlugin _plugin = null!;

    // New fakes and plugin before every test
    [TestInitialize]
    public void Setup()
    {
        _tourData = new FakeTourData();
        _bookingData = new FakeBookingData();
        _manager = new TourManager(_tourData, _bookingData);
        _plugin = new MuseumPlugin(_manager, () => Now);
    }

    // A tour that passes every rule, each test breaks one field
    private static Tour MakeValidTour()
    {
        return new Tour
        {
            Title = "Leonardo Highlights",
            Theme = "Renaissance",
            StartTime = Now.AddDays(3),
            DurationMinutes = 60,
            Language = "English",
            StepFree = true,
            Capacity = 20,
            Price = 10.25m,
            GuideId = 1,
        };
    }

    // Puts a tour straight into TourManager through the fake, skipping AddTour
    private Tour SeedTour(int id, int booked, string status)
    {
        Tour tour = MakeValidTour();
        tour.TourId = id;
        tour.BookedCount = booked;
        tour.Status = status;
        _tourData.Seed(tour);
        _manager.LoadTours();
        return tour;
    }

    // AG01: find_tours ignores capitals and spaces in the theme
    [TestMethod]
    [DataRow("renaissance")]
    [DataRow("RENAISSANCE")]
    [DataRow("renaissance ")]
    public void FindTours_ThemeAnyCase_FindsTour(string theme)
    {
        SeedTour(1, 0, "Scheduled");
        string result = _plugin.FindTours(theme: theme);
        StringAssert.Contains(result, "ID 1:");
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }

    // AG02: tour_details refuses an ID that is not stored
    [TestMethod]
    [DataRow(99)]
    [DataRow(0)]
    public void TourDetails_MissingId_ReturnsMessage(int tourId)
    {
        SeedTour(1, 0, "Scheduled");
        Assert.AreEqual("No tour with that ID.", _plugin.TourDetails(tourId));
    }
    
    // AG03: tour_details shows the places left
    [TestMethod]
    public void TourDetails_StoredTour_ShowsPlacesLeft()
    {
        SeedTour(1, 5, "Scheduled");
        StringAssert.Contains(_plugin.TourDetails(1), "15 of 20 places left");
    }

    // AG04: price_quote refuses zero or negative tickets
    [TestMethod]
    [DataRow(0, "Please ask for at least one ticket.")]
    [DataRow(-1, "Ticket numbers cannot be negative.")]
    public void PriceQuote_BadTickets_ReturnsMessage(int adults, string expected)
    {
        SeedTour(1, 0, "Scheduled");
        Assert.AreEqual(expected, _plugin.PriceQuote(1, adults));
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }

    // AG05: price_quote refuses a cancelled tour
    [TestMethod]
    public void PriceQuote_CancelledTour_ReturnsMessage()
    {
        SeedTour(1, 0, "Cancelled");
        Assert.AreEqual("Tour is cancelled.", _plugin.PriceQuote(1, 1));
    }

    // AG06: price_quote refuses a tour that has started
    [TestMethod]
    public void PriceQuote_StartedTour_ReturnsMessage()
    {
        SeedTour(1, 0, "Scheduled");
        MuseumPlugin atStart = new MuseumPlugin(_manager, () => Now.AddDays(3));
        Assert.AreEqual("Tour has already started.", atStart.PriceQuote(1, 1));
    }
    
    // AG07: price_quote refuses more tickets than places left
    [TestMethod]
    [DataRow(18, 3, "Only 2 places left.")]
    [DataRow(19, 2, "Only 1 place left.")]
    public void PriceQuote_TooManyTickets_ReturnsMessage(int booked, int adults, string expected)
    {
        SeedTour(1, booked, "Scheduled");
        Assert.AreEqual(expected, _plugin.PriceQuote(1, adults));
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }

    // AG08: price_quote gives the right total for one ticket of each type
    [TestMethod]
    public void PriceQuote_TicketMix_CorrectTotal()
    {
        SeedTour(1, 0, "Scheduled");
        string result = _plugin.PriceQuote(1, 1, 1, 1, 1);
        StringAssert.Contains(result, "£30.75");
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AG09: price_quote refuses an ID that is not stored
    [TestMethod]
    public void PriceQuote_MissingId_ReturnsMessage()
    {
        SeedTour(1, 0, "Scheduled");
        Assert.AreEqual("No tour with that ID.", _plugin.PriceQuote(99, 1));
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AG10: find_tours refuses a day that is not yyyy-MM-dd
    [TestMethod]
    [DataRow("01/12/2026")]
    [DataRow("tomorrow")]
    public void FindTours_BadDay_ReturnsMessage(string day)
    {
        SeedTour(1, 0, "Scheduled");
        Assert.AreEqual("Please give the day as yyyy-MM-dd.", _plugin.FindTours(day: day));
    }
    
    // AG11: find_tours max price must be between 0 and 9999.99
    [TestMethod]
    [DataRow("-0.01", true)]
    [DataRow("9999.99", false)]
    [DataRow("10000", true)]
    public void FindTours_MaxPrice_RefusedOutsideRange(string price, bool refused)
    {
        SeedTour(1, 0, "Scheduled");
        string result = _plugin.FindTours(maxPrice: decimal.Parse(price, CultureInfo.InvariantCulture));
        if (refused)
        {
            Assert.AreEqual("Please enter a price between 0 and 9999.99.", result);
        }
        else
        {
            StringAssert.Contains(result, "ID 1:");
        }
    }
    
    // AG12: tour_details shows "has started" from the start time, not one minute before
    [TestMethod]
    [DataRow(-1, false)]
    [DataRow(0, true)]
    public void TourDetails_StartTime_ShowsHasStarted(int minutes, bool started)
    {
        SeedTour(1, 0, "Scheduled");
        MuseumPlugin plugin = new MuseumPlugin(_manager, () => Now.AddDays(3).AddMinutes(minutes));
        string result = plugin.TourDetails(1);
        if (started)
        {
            StringAssert.Contains(result, "status: Scheduled (has started)");
        }
        else
        {
            StringAssert.Contains(result, "status: Scheduled,");
        }
    }
}