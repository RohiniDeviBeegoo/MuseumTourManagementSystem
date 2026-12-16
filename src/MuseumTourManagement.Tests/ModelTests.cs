using MuseumTourManagement.Core.Models;
namespace MuseumTourManagement.Tests;

// Unit tests for the calculated properties, written with MSTest (Microsoft, 2025a)
[TestClass]
public sealed class ModelTests
{
    // TC01: PlacesLeft is capacity minus places booked: none booked, some booked, full
    [TestMethod]
    [DataRow(10, 0, 10)]
    [DataRow(10, 4, 6)]
    [DataRow(10, 10, 0)]
    public void PlacesLeft_BookedCount_CapacityMinusBooked(int capacity, int booked, int expected)
    {
        Tour t = new Tour();
        t.Capacity = capacity;
        t.BookedCount = booked;
        Assert.AreEqual(expected, t.PlacesLeft);
    }
    
    // BC01: TotalPlaces adds adults, children, students and seniors
    [TestMethod]
    [DataRow(1, 2, 3, 4, 10)]
    [DataRow(0, 0, 0, 0, 0)]
    public void TotalPlaces_TicketMix_SumOfAllTypes(int adults, int children, int students, int seniors, int expected)
    {
        Booking b = new Booking();
        b.Adults = adults;
        b.Children = children;
        b.Students = students;
        b.Seniors = seniors;
        Assert.AreEqual(expected, b.TotalPlaces);
    }
}