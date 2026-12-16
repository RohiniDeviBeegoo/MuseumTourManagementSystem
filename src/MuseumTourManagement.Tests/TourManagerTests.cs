using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Tests.Fakes;
using System.Globalization;

namespace MuseumTourManagement.Tests;

// Each limit is tested just below, at and just above it (Myers, Sandler and Badgett, 2011); DataRow cases (Microsoft, 2026)
[TestClass]
public sealed class TourManagerTests
{
    // Fake tour database, new for every test
    private FakeTourData _tourData = null!;

    // Fake booking database, new for every test
    private FakeBookingData _bookingData = null!;

    // The class under test, built with fakes
    private TourManager _manager = null!;

    // Fixed "now" so time rules give the same result every run
    private static readonly DateTime Now = new DateTime(2026, 12, 1, 10, 0, 0);

    // New fakes before every test
    [TestInitialize]
    public void Setup()
    {
        _tourData = new FakeTourData();
        _bookingData = new FakeBookingData();
        _manager = new TourManager(_tourData, _bookingData);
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
    
    // A booking of 1 adult that passes every rule
    private static Booking MakeValidBooking(int tourId)
    {
        return new Booking
        {
            TourId = tourId,
            VisitorName = "Ada Lovelace",
            VisitorEmail = "ada@example.com",
            Adults = 1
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
    
    // Puts a booking straight into the fake, skipping AddBooking
    private void SeedBooking(int id, int tourId, int adults, string status)
    {
        Booking booking = MakeValidBooking(tourId);
        booking.BookingId = id;
        booking.Adults = adults;
        booking.Status = status;
        _bookingData.Seed(booking);
    }
    
    // CT01: Title cannot be blank
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void AddTour_BlankTitle_ThrowsArgumentException(string? title)
    {
        Tour tour = MakeValidTour();
        tour.Title = title!;
        ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
        Assert.AreEqual("Title cannot be blank", ex.Message);
        Assert.AreEqual(0, _tourData.SaveCalls);
    }

    // CT02: Title must be 100 characters or less
    [TestMethod]
    [DataRow(100, false)]
    [DataRow(101, true)]
    public void AddTour_TitleLength_RefusedAbove100(int length, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.Title = new string('a', length);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Title must be 100 characters or less", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }

    // CT03: Theme must be 50 characters or less
    [TestMethod]
    [DataRow(50, false)]
    [DataRow(51, true)]
    public void AddTour_ThemeLength_RefusedAbove50(int length, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.Theme = new string('a', length);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Theme must be 50 characters or less", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }

    // CT04: Language must be 30 characters or less
    [TestMethod]
    [DataRow(30, false)]
    [DataRow(31, true)]
    public void AddTour_LanguageLength_RefusedAbove30(int length, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.Language = new string('a', length);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Language must be 30 characters or less", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }

    // CT05: Duration must be more than 0
    [TestMethod]
    [DataRow(1, false)]
    [DataRow(0, true)]
    public void AddTour_Duration_RefusedBelow1(int minutes, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.DurationMinutes = minutes;
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Duration must be more than 0", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }

    // CT06: Price cannot be negative
    [TestMethod]
    [DataRow("0", false)]
    [DataRow("-0.01", true)]
    public void AddTour_NegativePrice_Refused(string price, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.Price = decimal.Parse(price, CultureInfo.InvariantCulture);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Price cannot be negative", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }
    
    // CT07: Price cannot be more than 9999.99
    [TestMethod]
    [DataRow("9999.99", false)]
    [DataRow("10000", true)]
    public void AddTour_PriceAbove9999_99_Refused(string price, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.Price = decimal.Parse(price, CultureInfo.InvariantCulture);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Price cannot be more than 9999.99", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }
    
    // CT08: Capacity must be at least 1
    [TestMethod]
    [DataRow(1, false)]
    [DataRow(0, true)]
    public void AddTour_Capacity_RefusedBelow1(int capacity, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.Capacity = capacity;
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Capacity must be at least 1", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }
    
    // CT09: Price can only have 2 decimal places
    [TestMethod]
    [DataRow("10.25", false)]
    [DataRow("10.255", true)]
    public void AddTour_PriceDecimals_RefusedAbove2(string price, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.Price = decimal.Parse(price, CultureInfo.InvariantCulture);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("Price can only have 2 decimal places", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }
    
    
    // AT01: A start time at or before now is refused, one minute later is accepted
    [TestMethod]
    [DataRow(-1, true)]
    [DataRow(0, true)]
    [DataRow(1, false)]
    public void AddTour_StartTime_RefusedAtOrBeforeNow(int minutes, bool refused)
    {
        Tour tour = MakeValidTour();
        tour.StartTime = Now.AddMinutes(minutes);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddTour(tour, Now));
            Assert.AreEqual("A new tour cannot be in the past", ex.Message);
            Assert.AreEqual(0, _tourData.SaveCalls);
        }
        else
        {
            _manager.AddTour(tour, Now);
            Assert.AreEqual(1, _tourData.SaveCalls);
        }
    }
    
    // AT02: A guide that does not exist is refused and nothing is saved
    [TestMethod]
    public void AddTour_UnknownGuide_ThrowsKeyNotFoundException()
    {
        Tour tour = MakeValidTour();
        tour.GuideId = 6;
        KeyNotFoundException ex = Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.AddTour(tour, Now)); 
        Assert.AreEqual("Guide not found", ex.Message);
        Assert.AreEqual(0, _tourData.SaveCalls);
    }
    
    // AT03: AddTour sets the new ID, Scheduled status and 0 bookings
    [TestMethod]
    public void AddTour_ValidTour_SavedAsScheduledWithNoBookings()
    {
        Tour tour = MakeValidTour();
        tour.BookedCount = 5;
        tour.Status = "Cancelled";
        _manager.AddTour(tour, Now);
        Assert.AreEqual(1, tour.TourId);
        Assert.AreEqual("Scheduled", tour.Status);
        Assert.AreEqual(0, tour.BookedCount); 
        Assert.AreEqual(1, _manager.TourCount);
        Assert.AreSame(tour, _manager.GetTour(1));
    }

    // UT01: Updating a tour that does not exist is refused
    [TestMethod]
    public void UpdateTour_MissingTour_ThrowsKeyNotFoundException()
    {
        Tour edit = MakeValidTour();
        edit.TourId = 99;
        Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.UpdateTour(edit, Now));
        Assert.AreEqual(0, _tourData.UpdateCalls);
    }
    
    // UT02: Capacity 5 is accepted with 5 booked, 4 is refused
    [TestMethod]
    [DataRow(5, false)]
    [DataRow(4, true)]
    public void UpdateTour_CapacityBelowBooked_Refused(int capacity, bool refused)
    {
        SeedTour(1, 5, "Scheduled");
        Tour edit = MakeValidTour();
        edit.TourId = 1;
        edit.Capacity = capacity;
        if (refused)
        {
            InvalidOperationException ex =
                Assert.ThrowsExactly<InvalidOperationException>(() => _manager.UpdateTour(edit, Now));
            Assert.AreEqual("Capacity cannot be below the 5 places already booked", ex.Message);
            Assert.AreEqual(0, _tourData.UpdateCalls);
        }
        else
        {
            _manager.UpdateTour(edit, Now);
            Assert.AreEqual(1, _tourData.UpdateCalls);
        }
    }

    // UT03: UpdateTour keeps the old BookedCount and Status
    [TestMethod] 
    public void UpdateTour_KeepsBookedCountAndStatus() 
    { 
        SeedTour(1, 5, "Cancelled"); 
        Tour edit = MakeValidTour(); 
        edit.TourId = 1; 
        edit.BookedCount = 0; 
        edit.Status = "Scheduled"; 
        _manager.UpdateTour(edit, Now); 
        Assert.AreEqual(5, _manager.GetTour(1).BookedCount); 
        Assert.AreEqual("Cancelled", _manager.GetTour(1).Status); 
        Assert.AreEqual(1, _tourData.UpdateCalls);
    }    
        
    // UT04: Updating to a guide that does not exist is refused
    [TestMethod] 
    public void UpdateTour_UnknownGuide_ThrowsKeyNotFoundException() 
    { 
        SeedTour(1, 0, "Scheduled"); 
        Tour edit = MakeValidTour(); 
        edit.TourId = 1; 
        edit.GuideId = 6; 
        KeyNotFoundException ex = Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.UpdateTour(edit, Now)); 
        Assert.AreEqual("Guide not found", ex.Message); 
        Assert.AreEqual(0, _tourData.UpdateCalls);
    }    
        
    // UT05: A refused update leaves the old tour unchanged
    [TestMethod]
    public void UpdateTour_Refused_OldTourUnchanged() 
    { 
        Tour seeded = SeedTour(1, 0, "Scheduled");
        Tour edit = MakeValidTour();
        edit.TourId = 1;
        edit.Title = "";
        Assert.ThrowsExactly<ArgumentException>(() => _manager.UpdateTour(edit, Now)); 
        Assert.AreSame(seeded, _manager.GetTour(1)); 
        Assert.AreEqual("Leonardo Highlights", _manager.GetTour(1).Title);
    }
    
    // UT06: A valid update saves the new title and capacity
    [TestMethod]
    public void UpdateTour_ValidEdit_NewValuesSaved()
    {
        SeedTour(1, 0, "Scheduled");
        Tour edit = MakeValidTour();
        edit.TourId = 1;
        edit.Title = "Leonardo Workshop";
        edit.Capacity = 30;
        _manager.UpdateTour(edit, Now);
        Assert.AreEqual("Leonardo Workshop", _manager.GetTour(1).Title);
        Assert.AreEqual(30, _manager.GetTour(1).Capacity);
        Assert.AreEqual(1, _tourData.UpdateCalls);
    }
    
    // UT07: Moving a start time to now or earlier is refused, one minute later is accepted
    [TestMethod]
    [DataRow(-1, true)]
    [DataRow(0, true)]
    [DataRow(1, false)]
    public void UpdateTour_MovedStartTime_RefusedAtOrBeforeNow(int minutes, bool refused)
    {
        SeedTour(1, 0, "Scheduled");
        Tour edit = MakeValidTour();
        edit.TourId = 1;
        edit.StartTime = Now.AddMinutes(minutes);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.UpdateTour(edit, Now));
            Assert.AreEqual("A tour cannot be moved into the past", ex.Message);
            Assert.AreEqual(0, _tourData.UpdateCalls);
            Assert.AreEqual(Now.AddDays(3), _manager.GetTour(1).StartTime);
        }
        else
        {
            _manager.UpdateTour(edit, Now);
            Assert.AreEqual(1, _tourData.UpdateCalls);
        }
        
    }
    
    // UT08: A tour already in the past can still be edited if its start time stays the same
    [TestMethod]
    public void UpdateTour_PastTourSameStartTime_Accepted()
    {
        Tour seeded = SeedTour(1, 0, "Scheduled");
        seeded.StartTime = Now.AddDays(-1);
        Tour edit = MakeValidTour();
        edit.TourId = 1;
        edit.StartTime = Now.AddDays(-1);
        edit.Title = "Leonardo Workshop";
        _manager.UpdateTour(edit, Now);
        Assert.AreEqual("Leonardo Workshop", _manager.GetTour(1).Title);
        Assert.AreEqual(1, _tourData.UpdateCalls);
    }
    
    // CN01: Cancelling a missing tour is refused
    [TestMethod]
    public void CancelTour_MissingTour_ThrowsKeyNotFoundException()
    {
        Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.CancelTour(99, Now));
        Assert.AreEqual(0, _tourData.CancelCalls);
    }
    
    // CN02: A tour cannot be cancelled twice
    [TestMethod]
    public void CancelTour_AlreadyCancelled_ThrowsInvalidOperationException()
    {
        SeedTour(1, 0, "Cancelled");
        InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.CancelTour(1, Now));
        Assert.AreEqual("Tour is already cancelled", ex.Message); 
        Assert.AreEqual(0, _tourData.CancelCalls);
    }
    
    // CN03: A tour starting at or before now cannot be cancelled, one minute later can
    [TestMethod]
    [DataRow(-1, true)]
    [DataRow(0, true)]
    [DataRow(1, false)]
    public void CancelTour_StartTime_RefusedAtOrBeforeNow(int minutes, bool refused)
    {
        Tour seeded = SeedTour(1, 0, "Scheduled");
        seeded.StartTime = Now.AddMinutes(minutes);
        if (refused)
        {
            InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.CancelTour(1, Now));
            Assert.AreEqual("Tour has already started", ex.Message);
            Assert.AreEqual(0, _tourData.CancelCalls);
        }
        else
        {
            _manager.CancelTour(1, Now);
            Assert.AreEqual(1, _tourData.CancelCalls);
        }
    }
    
    // CN04: A scheduled future tour becomes cancelled
    [TestMethod]
    public void CancelTour_ScheduledTour_StatusBecomesCancelled()
    {
        SeedTour(1, 0, "Scheduled");
        _manager.CancelTour(1, Now);
        Assert.AreEqual("Cancelled", _manager.GetTour(1).Status);
        Assert.AreEqual(1, _tourData.CancelCalls);
    }
    
    // RM01: Removing a tour that does not exist is refused
    [TestMethod]
    public void RemoveTour_MissingTour_ThrowsKeyNotFoundException()
    {
        Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.RemoveTour(99));
        Assert.AreEqual(0, _tourData.DeleteCalls);
    }
    
    // RM02: A tour with bookings is refused and stays in the table
    [TestMethod]
    public void RemoveTour_TourWithBookings_ThrowsAndKeepsTour()
    {
        Tour seeded = SeedTour(1, 3, "Scheduled");
        _tourData.ToursWithBookings = [1];
        InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.RemoveTour(1));
        Assert.AreEqual("This tour still has bookings or stops", ex.Message);
        Assert.AreSame(seeded, _manager.GetTour(1));
        Assert.AreEqual(1, _manager.TourCount);
    }
    
    // RM03: A tour with no bookings is removed
    [TestMethod]
    public void RemoveTour_NoBookings_TourRemoved()
    {
        SeedTour(1, 0, "Scheduled");
        _manager.RemoveTour(1);
        Assert.AreEqual(0, _manager.TourCount);
        Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.GetTour(1));
        Assert.AreEqual(1, _tourData.DeleteCalls);
    }
    
    // LG01: LoadTours puts every stored tour in the table
    [TestMethod]
    public void LoadTours_ThreeTours_AllLoaded()
    {
        SeedTour(1, 0, "Scheduled");
        Tour second = SeedTour(2, 0, "Scheduled");
        SeedTour(3, 0, "Cancelled");
        Assert.AreEqual(3, _manager.TourCount);
        Assert.AreSame(second, _manager.GetTour(2));
    }
    
    // LG02: GetTour with an unknown ID throws
    [TestMethod]
    public void GetTour_MissingTour_ThrowsKeyNotFoundException()
    {
        Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.GetTour(99));
    }
    
    // LG03: GetAllTours includes cancelled tours and sorts by start time
    [TestMethod]
    public void GetAllTours_MixedStatus_AllInTimeOrder()
    {
        Tour a = SeedTour(1, 0, "Scheduled");
        a.StartTime = Now.AddDays(3);
        Tour b = SeedTour(2, 0, "Cancelled");
        b.StartTime = Now.AddDays(1);
        Tour c = SeedTour(3, 0, "Scheduled");
        c.StartTime = Now.AddDays(2);
        Tour[] all = _manager.GetAllTours();
        Assert.HasCount(3, all);
        Assert.AreEqual(2, all[0].TourId);
        Assert.AreEqual(3, all[1].TourId);
        Assert.AreEqual(1, all[2].TourId);
    }
    
    // LG04: GetAllTours with no tours returns an empty array
    [TestMethod]
    public void GetAllTours_NoTours_ReturnsEmpty()
    {
        Tour[] all = _manager.GetAllTours();
        Assert.IsEmpty(all);
    }
        
    // FT01: With no filters, cancelled and started tours are hidden and the rest are in the same time order
    [TestMethod]
    public void FilterTours_NoFilters_HidesCancelledAndStartedInTimeOrder()
    {
        Tour t1 = SeedTour(1, 0, "Scheduled");
        t1.StartTime = Now.AddDays(2);
        Tour t2 = SeedTour(2, 0, "Cancelled");
        t2.StartTime = Now.AddDays(1);
        Tour t3 = SeedTour(3, 0, "Scheduled");
        t3.StartTime = Now.AddHours(-1);
        Tour t4 = SeedTour(4, 0, "Scheduled");
        t4.StartTime = Now.AddDays(1);
        Tour[] result = _manager.FilterTours(null, null, null, false, null, Now);
        Assert.HasCount(2, result);
        Assert.AreEqual(4, result[0].TourId);
        Assert.AreEqual(1, result[1].TourId);
    }
    
    // FT02: A tour starting exactly now is hidden, one minute later is shown
    [TestMethod]
    public void FilterTours_StartingNow_Hidden()
    {
        Tour t1 = SeedTour(1, 0, "Scheduled");
        t1.StartTime = Now;
        Tour t2 = SeedTour(2, 0, "Scheduled");
        t2.StartTime = Now.AddMinutes(1);
        Tour[] result = _manager.FilterTours(null, null, null, false, null, Now);
        Assert.HasCount(1, result);
        Assert.AreEqual(2, result[0].TourId);
    }
    
    // FT03: The day filter shows only tours on that day
    [TestMethod]
    public void FilterTours_Day_OnlyThatDay()
    {
        Tour t1 = SeedTour(1, 0, "Scheduled");
        t1.StartTime = Now.AddDays(1);
        Tour t2 = SeedTour(2, 0, "Scheduled");
        t2.StartTime = Now.AddDays(2);
        Tour[] result = _manager.FilterTours(new DateTime(2026, 12, 2), null, null, false, null, Now);
        Assert.HasCount(1, result);
        Assert.AreEqual(1, result[0].TourId);
    }
    
    // FT04: The theme and language filters show only matching tours
    [TestMethod]
    public void FilterTours_ThemeAndLanguage_OnlyMatches()
    {
        SeedTour(1, 0, "Scheduled");
        Tour t2 = SeedTour(2, 0, "Scheduled");
        t2.Theme = "Science";
        t2.Language = "Italian";
        Tour[] byTheme = _manager.FilterTours(null, "Science", null, false, null, Now);
        Assert.HasCount(1, byTheme);
        Assert.AreEqual(2, byTheme[0].TourId);
        
        Tour[] byLanguage = _manager.FilterTours(null, null, "English", false, null, Now);
        Assert.HasCount(1, byLanguage);
        Assert.AreEqual(1, byLanguage[0].TourId);
    }
    
    // FT05: Step free only hides tours that are not step free
    [TestMethod]
    public void FilterTours_StepFreeOnly_HidesOthers()
    {
        SeedTour(1, 0, "Scheduled");
        Tour t2 = SeedTour(2, 0, "Scheduled");
        t2.StepFree = false;
        Tour[] result = _manager.FilterTours(null, null, null, true, null, Now);
        Assert.HasCount(1, result);
        Assert.AreEqual(1, result[0].TourId);
    }
    
    // FT06: Max price 10.25 shows a 10.25 tour and hides a 10.26 tour
    [TestMethod]
    public void FilterTours_MaxPrice_EqualIncluded()
    {
        SeedTour(1, 0, "Scheduled");
        Tour t2 = SeedTour(2, 0, "Scheduled");
        t2.Price = 10.26m;
        Tour[] result = _manager.FilterTours(null, null, null, false, 10.25m, Now);
        Assert.HasCount(1, result);
        Assert.AreEqual(1, result[0].TourId);
    }
    
    // FT07: When no tour matches, FilterTours returns an empty array
    [TestMethod]
    public void FilterTours_NoneMatch_ReturnsEmpty()
    {
        SeedTour(1, 0, "Cancelled");
        Tour[] result = _manager.FilterTours(null, null, null, false, null, Now);
        Assert.IsEmpty(result);
    }
    
    // FT08: An empty theme and language act as no filter
    [TestMethod]
    public void FilterTours_EmptyThemeAndLanguage_NoFilter()
    {
        SeedTour(1, 0, "Scheduled");
        Tour t2 = SeedTour(2, 0, "Scheduled");
        t2.Theme = "Science";
        t2.Language = "Italian";
        Tour[] result = _manager.FilterTours(null, "", "", false, null, Now);
        Assert.HasCount(2, result);
        Assert.AreEqual(1, result[0].TourId);
        Assert.AreEqual(2, result[1].TourId);
    }
    
    // FT09: With every filter set, only the tour passing all of them is shown
    [TestMethod]
    public void FilterTours_AllFilters_OnlyFullMatch()
    {
        SeedTour(1, 0, "Scheduled");
        Tour t2 = SeedTour(2, 0, "Scheduled");
        t2.Theme = "Science";
        Tour t3 = SeedTour(3, 0, "Scheduled");
        t3.Language = "Italian";
        Tour t4 = SeedTour(4, 0, "Scheduled");
        t4.StepFree = false;
        Tour t5 = SeedTour(5, 0, "Scheduled");
        t5.Price = 10.26m;
        Tour t6 = SeedTour(6, 0, "Scheduled");
        t6.StartTime = Now.AddDays(4);
        Tour[] result = _manager.FilterTours(new DateTime(2026, 12, 4), "Renaissance", "English", true, 10.25m, Now);
        Assert.HasCount(1, result);
        Assert.AreEqual(1, result[0].TourId);
    }
    
    // CP01: CalculateTotalPrice applies the discounts and rounds the total once, halves up
    [TestMethod]
    [DataRow(1, 0, 0, 0, "10.25")]
    [DataRow(0, 1, 0, 0, "5.13")]
    [DataRow(0, 2, 0, 0, "10.25")]
    [DataRow(0, 0, 1, 0, "8.20")]
    [DataRow(0, 0, 0, 1, "7.18")]
    [DataRow(2, 1, 1, 1, "41.00")]
    public void CalculateTotalPrice_TicketMix_RoundHalfUp(int adults, int children, int students, int seniors,
        string expected)
    {
        Booking booking = MakeValidBooking(1);
        booking.Adults = adults;
        booking.Children = children;
        booking.Students = students;
        booking.Seniors = seniors;
        decimal total = _manager.CalculateTotalPrice(booking, 10.25m);
        Assert.AreEqual(decimal.Parse(expected, CultureInfo.InvariantCulture), total);
    }
    
    // AB01: Booking a tour that does not exist is refused
    [TestMethod]
    public void AddBooking_MissingTour_ThrowsKeyNotFoundException()
    {
        Booking booking = MakeValidBooking(99);
        Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.AddBooking(booking, Now));
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }

    // AB02: A blank visitor name is refused
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void AddBooking_BlankName_ThrowsArgumentException(string? name)
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.VisitorName = name!;
        ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddBooking(booking, Now));
        Assert.AreEqual("Visitor name cannot be blank", ex.Message);
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AB03: A name of 100 characters is accepted, 101 is refused
    [TestMethod]
    [DataRow(100, false)]
    [DataRow(101, true)]
    public void AddBooking_NameLength_RefusedAbove100(int length, bool refused)
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.VisitorName = new string('a', length);
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddBooking(booking, Now));
            Assert.AreEqual("Visitor name must be 100 characters or less", ex.Message);
            Assert.AreEqual(0, _bookingData.SaveCalls);
        }
        else
        {
            _manager.AddBooking(booking, Now);
            Assert.AreEqual(1, _bookingData.SaveCalls);
        }
    }
    
    // AB04: A blank visitor email is refused
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void AddBooking_BlankEmail_ThrowsArgumentException(string? email)
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.VisitorEmail = email!;
        ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddBooking(booking, Now));
        Assert.AreEqual("Email cannot be blank", ex.Message);
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AB05: An email without an @ is refused
    [TestMethod]
    public void AddBooking_EmailWithoutAt_ThrowsArgumentException()
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.VisitorEmail = "ada.example.com";
        ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddBooking(booking, Now));
        Assert.AreEqual("Email must contain an @", ex.Message);
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AB06: An email of 100 characters is accepted, 101 is refused
    [TestMethod]
    [DataRow(100, false)]
    [DataRow(101, true)]
    public void AddBooking_EmailLength_RefusedAbove100(int length, bool refused)
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.VisitorEmail = new string('a', length - 12) + "@example.com";
        if (refused)
        {
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddBooking(booking, Now));
            Assert.AreEqual("Email must be 100 characters or less", ex.Message);
            Assert.AreEqual(0, _bookingData.SaveCalls);
        }
        else
        {
            _manager.AddBooking(booking, Now);
            Assert.AreEqual(1, _bookingData.SaveCalls);
        }
    }
    
    // AB07: A negative number of any ticket type is refused
    [TestMethod]
    [DataRow(-1, 0, 0, 0)]
    [DataRow(0, -1, 0, 0)]
    [DataRow(0, 0, -1, 0)]
    [DataRow(0, 0, 0, -1)]
    public void AddBooking_NegativeTickets_ThrowsArgumentException(int adults, int children, int students, int seniors)
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.Adults = adults;
        booking.Children = children;
        booking.Students = students;
        booking.Seniors = seniors;
        ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddBooking(booking, Now));
        Assert.AreEqual("Ticket numbers cannot be negative", ex.Message);
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AB08: A booking with zero tickets is refused
    [TestMethod]
    public void AddBooking_ZeroTickets_ThrowsArgumentException()
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.Adults = 0;
        ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => _manager.AddBooking(booking, Now));
        Assert.AreEqual("Enter at least one ticket", ex.Message);
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AB09: Booking a cancelled tour is refused
    [TestMethod]
    public void AddBooking_CancelledTour_ThrowsInvalidOperationException()
    {
        SeedTour(1, 0, "Cancelled");
        Booking booking = MakeValidBooking(1);
        InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.AddBooking(booking, Now));
        Assert.AreEqual("Tour is cancelled", ex.Message);
        Assert.AreEqual(0, _bookingData.SaveCalls);
    }
    
    // AB10: A tour starting at or before now cannot be booked, one minute later can
    [TestMethod]
    [DataRow(-1, true)]
    [DataRow(0, true)]
    [DataRow(1, false)]
    public void AddBooking_StartTime_RefusedAtOrBeforeNow(int minutes, bool refused)
    {
        Tour seeded = SeedTour(1, 0, "Scheduled");
        seeded.StartTime = Now.AddMinutes(minutes);
        Booking booking = MakeValidBooking(1);

        if (refused)
        {
            InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.AddBooking(booking, Now));
            Assert.AreEqual("Tour has already started", ex.Message);
            Assert.AreEqual(0, _bookingData.SaveCalls);
        }
        else
        {
            _manager.AddBooking(booking, Now);
            Assert.AreEqual(1, _bookingData.SaveCalls);
        }
    }
    
    // AB11: With 2 places left, 2 tickets are accepted and 3 are refused
    [TestMethod]
    [DataRow(2, false)]
    [DataRow(3, true)]
    public void AddBooking_PlacesLeft_RefusedAboveLimit(int tickets, bool refused)
    {
        SeedTour(1, 18, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.Adults = tickets;

        if (refused)
        {
            InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.AddBooking(booking, Now));
            Assert.AreEqual("Only 2 places left", ex.Message);
            Assert.AreEqual(0, _bookingData.SaveCalls);
            Assert.AreEqual(18, _manager.GetTour(1).BookedCount);
        }
        else
        {
            _manager.AddBooking(booking, Now);
            Assert.AreEqual(20, _manager.GetTour(1).BookedCount);
        }
    }
    
    // AB12: A valid booking gets its ID, price, time, Confirmed status and adds its own places
    [TestMethod]
    public void AddBooking_ValidBooking_SavesAndPlacesAdded()
    {
        SeedTour(1, 0, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.Adults = 2;
        booking.Children = 1;
        _manager.AddBooking(booking, Now);
        Assert.AreEqual(1, booking.BookingId);
        Assert.AreEqual(25.63m, booking.TotalPrice);
        Assert.AreEqual(Now, booking.BookedAt);
        Assert.AreEqual("Confirmed", booking.Status);
        Assert.AreEqual(3, _manager.GetTour(1).BookedCount);
        Assert.AreEqual(1, _bookingData.SaveCalls);
    }
    
    // AB13: With 1 place left, 1 ticket is accepted and 2 are refused with "place"
    [TestMethod]
    [DataRow(1, false)]
    [DataRow(2, true)]
    public void AddBooking_OnePlaceLeft_SingularMessage(int tickets, bool refused)
    {
        SeedTour(1, 19, "Scheduled");
        Booking booking = MakeValidBooking(1);
        booking.Adults = tickets;

        if (refused)
        {
            InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.AddBooking(booking, Now));
            Assert.AreEqual("Only 1 place left", ex.Message);
            Assert.AreEqual(0, _bookingData.SaveCalls);
            Assert.AreEqual(19, _manager.GetTour(1).BookedCount);
        }
        else
        {
            _manager.AddBooking(booking, Now);
            Assert.AreEqual(20, _manager.GetTour(1).BookedCount);
        }
    }
    
    // CB01: Cancelling a booking that does not exist is refused
    [TestMethod]
    public void CancelBooking_MissingBooking_ThrowsKeyNotFoundException()
    {
        KeyNotFoundException ex = Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.CancelBooking(99, Now));
        Assert.AreEqual("Booking not found", ex.Message);
        Assert.AreEqual(0, _bookingData.CancelCalls);
    }
    
    // CB02: A booking cannot be cancelled twice
    [TestMethod]
    public void CancelBooking_AlreadyCancelled_ThrowsInvalidOperationException()
    {
        SeedTour(1, 0, "Scheduled");
        SeedBooking(1, 1, 2, "Cancelled");
        InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.CancelBooking(1, Now));
        Assert.AreEqual("Already cancelled", ex.Message);
        Assert.AreEqual(0, _bookingData.CancelCalls);
    }
    
    // CB03: Cancelling 24 hours or less before the start is refused, 24 hours and 1 minute is accepted
    [TestMethod]
    [DataRow(1439, true)]
    [DataRow(1440, true)]
    [DataRow(1441, false)]
    public void CancelBooking_StartTime_RefusedWithin24Hours(int minutes, bool refused)
    {
        Tour seeded = SeedTour(1, 2, "Scheduled");
        seeded.StartTime = Now.AddMinutes(minutes);
        SeedBooking(1, 1, 2, "Confirmed");

        if (refused)
        {
            InvalidOperationException ex = Assert.ThrowsExactly<InvalidOperationException>(() => _manager.CancelBooking(1, Now));
            Assert.AreEqual("Too late to cancel", ex.Message);
            Assert.AreEqual(0, _bookingData.CancelCalls);
        }
        else
        {
            _manager.CancelBooking(1, Now);
            Assert.AreEqual(1, _bookingData.CancelCalls);
        }
    }
    
    // CB04: A valid cancel sets the booking to Cancelled and gives its places back
    [TestMethod]
    public void CancelBooking_ValidBooking_CancelledAndPlacesReturned()
    {
        SeedTour(1, 2, "Scheduled");
        SeedBooking(1, 1, 2, "Confirmed");
        _manager.CancelBooking(1, Now);
        Assert.AreEqual("Cancelled", _bookingData.GetBooking(1)!.Status);
        Assert.AreEqual(0, _manager.GetTour(1).BookedCount);
        Assert.AreEqual(1, _bookingData.CancelCalls);
    }
    
    // CB05: A booking on a cancelled tour can be cancelled even 1 hour before the start
    [TestMethod]
    public void CancelBooking_CancelledTourWithin24Hours_Allowed()
    {
        Tour seeded = SeedTour(1, 2, "Cancelled");
        seeded.StartTime = Now.AddHours(1);
        SeedBooking(1, 1, 2, "Confirmed");
        _manager.CancelBooking(1, Now);
        Assert.AreEqual(1, _bookingData.CancelCalls);
    }
    
    // GB01: A stored booking is found by its ID
    [TestMethod]
    public void GetBooking_StoredBooking_ReturnsIt()
    {
        SeedBooking(5, 1, 2, "Confirmed");
        Booking found = _manager.GetBooking(5);
        Assert.AreEqual(5, found.BookingId);
        Assert.AreEqual(1, found.TourId);
        Assert.AreEqual(2, found.Adults);
    }

    // GB02: An ID that isn't stored is refused
    [TestMethod]
    [DataRow(99)]
    [DataRow(0)]
    public void GetBooking_MissingId_ThrowsKeyNotFoundException(int bookingId)
    {
        SeedBooking(1, 1, 2, "Confirmed");
        KeyNotFoundException ex = Assert.ThrowsExactly<KeyNotFoundException>(() => _manager.GetBooking(bookingId));
        Assert.AreEqual("Booking not found", ex.Message);
    }
    
    // GB03: A cancelled booking is still returned
    [TestMethod]
    public void GetBooking_CancelledBooking_StillReturned()
    {
        SeedBooking(3, 1, 2, "Cancelled");
        Booking found = _manager.GetBooking(3);
        Assert.AreEqual("Cancelled", found.Status);
    }
}

