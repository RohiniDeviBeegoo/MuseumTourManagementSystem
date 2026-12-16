using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Tests;

// Each test sets the data, calls one method and checks the result (Microsoft, 2025b)
[TestClass]
public sealed class TourSorterTests
{
    // Builds a tour with only the ID and start time the sort uses
    private static Tour MakeTour(int id, DateTime start)
    {
        return new Tour {TourId = id, StartTime = start};
    }
    
    // SR01: Tours in the wrong time order come back earliest first
    [TestMethod]
    public void MergeSort_ThreeToursOutOfTimeOrder_SortedByStartTimeAscending()
    {
        Tour[] tours =
        {
            MakeTour(1, new DateTime(2026, 12, 1, 11, 0, 0)),
            MakeTour(2, new DateTime(2026, 12, 1, 9, 0, 0)),
            MakeTour(3, new DateTime(2026, 12, 1, 10, 0, 0))
        };
        
        TourSorter.MergeSort(tours, 0, tours.Length - 1);
        
        Assert.HasCount(3, tours);
        Assert.AreEqual(2, tours[0].TourId);
        Assert.AreEqual(3, tours[1].TourId);
        Assert.AreEqual(1, tours[2].TourId);
    }
    
    // SR02: An empty array is sorted without crashing and stays empty
    [TestMethod]
    public void MergeSort_EmptyArray_StaysEmpty()
    {
        Tour[] tours = new Tour[0];
        
        TourSorter.MergeSort(tours, 0, tours.Length - 1);
        
        Assert.IsEmpty(tours);
    }
    
    // SR03: A single tour comes back as the same tour
    [TestMethod]
    public void MergeSort_SingleTour_SameTourReturned()
    {
        Tour only = MakeTour(5, new DateTime(2026, 12, 1, 14, 0, 0));
        Tour[] tours = { only };
        
        TourSorter.MergeSort(tours, 0, tours.Length - 1);
        
        Assert.HasCount(1, tours);
        Assert.AreSame(only, tours[0]);
    }
    
    // SR04: Five tours already in time order keep their time order
    [TestMethod]
    public void MergeSort_AlreadySorted_OrderUnchanged()
    {
        Tour[] tours =
        {
            MakeTour(4, new DateTime(2026, 12, 1, 9, 0, 0)),
            MakeTour(9, new DateTime(2026, 12, 1, 10, 0, 0)),
            MakeTour(1, new DateTime(2026, 12, 1, 11, 0, 0)),
            MakeTour(7, new DateTime(2026, 12, 1, 12, 0, 0)),
            MakeTour(2, new DateTime(2026, 12, 1, 13, 0, 0)),
        };
        
        TourSorter.MergeSort(tours, 0, tours.Length - 1);
        
        Assert.HasCount(5, tours);
        
        Assert.AreEqual(4, tours[0].TourId);
        Assert.AreEqual(9, tours[1].TourId);
        Assert.AreEqual(1, tours[2].TourId);
        Assert.AreEqual(7, tours[3].TourId);
        Assert.AreEqual(2, tours[4].TourId);
    }
    
    // SR05: Two tours at the same time come back lower TourId first
    [TestMethod]
    public void MergeSort_SameStartTime_LowerTourIdFirst()
    {
        Tour[] tours =
        {
            MakeTour(7, new DateTime(2026, 12, 1, 10, 0, 0)),
            MakeTour(3, new DateTime(2026, 12, 1, 10, 0, 0)),
        };
        
        TourSorter.MergeSort(tours, 0, tours.Length - 1);
        
        Assert.HasCount(2, tours);
        Assert.AreEqual(3, tours[0].TourId);
        Assert.AreEqual(7, tours[1].TourId);
    }
    
    // SR06: 100 tours at random times come back with every neighbour pair in order
    [TestMethod]
    public void MergeSort_HundredRandomTours_EveryNeighbourInOrder()
    {
        Random rng = new Random(42);
        DateTime baseDate = new DateTime(2026, 12, 1, 9, 0, 0);
        Tour[] tours = new Tour[100];

        for (int i = 0; i < 100; i++)
        {
            tours[i] = MakeTour(i + 1, baseDate.AddMinutes(rng.Next(0, 4320)));
        }
        
        TourSorter.MergeSort(tours, 0, tours.Length - 1);
        Assert.HasCount(100, tours);
        
        for (int i = 0; i < 99; i++)
        {
            Tour a = tours[i];
            Tour b = tours[i + 1];
            Assert.IsTrue(a.StartTime < b.StartTime || (a.StartTime == b.StartTime && a.TourId < b.TourId));
        }
    }
    
    // SR07: Sorting 100 tours keeps every TourId exactly once
    [TestMethod]
    public void MergeSort_HundredRandomTours_NoTourLostOrDuplicated()
    {
        Random rng = new Random(42);
        DateTime baseDate = new DateTime(2026, 12, 1, 9, 0, 0);
        Tour[] tours = new Tour[100];

        for (int i = 0; i < 100; i++)
        {
            tours[i] = MakeTour(i + 1, baseDate.AddMinutes(rng.Next(0, 4320)));
        }
        
        TourSorter.MergeSort(tours, 0, tours.Length - 1);
        Assert.HasCount(100, tours);
        
        bool[] seen = new bool[101];

        for (int i = 0; i < 100; i++)
        {
            int id = tours[i].TourId;
            Assert.IsFalse(seen[id]);
            seen[id] = true;
        }
        
        for (int id = 1; id <= 100; id++)
        {
            Assert.IsTrue(seen[id]);
        }
    }
    
    // SR08: CopyFirst with count 0 returns an empty array
    [TestMethod]
    public void CopyFirst_CountZero_ReturnsEmptyArray()
    {
        Tour[] tours =
        {
            MakeTour(1, new DateTime(2026, 12, 1, 9, 0, 0)),
            MakeTour(2, new DateTime(2026, 12, 1, 10, 0, 0)),
            MakeTour(3, new DateTime(2026, 12, 1, 11, 0, 0)),
            MakeTour(4, new DateTime(2026, 12, 1, 12, 0, 0)),
            MakeTour(5, new DateTime(2026, 12, 1, 13, 0, 0)),
        };

        Tour[] result = TourSorter.CopyFirst(tours, 0);
        
        Assert.IsEmpty(result);
    }
    
    // SR09: CopyFirst with count 2 returns the first 2 of 5 tours
    [TestMethod]
    public void CopyFirst_CountTwoOfFive_ReturnsFirstTwoTours()
    {
        Tour[] tours =
        {
            MakeTour(1, new DateTime(2026, 12, 1, 9, 0, 0)),
            MakeTour(2, new DateTime(2026, 12, 1, 10, 0, 0)),
            MakeTour(3, new DateTime(2026, 12, 1, 11, 0, 0)),
            MakeTour(4, new DateTime(2026, 12, 1, 12, 0, 0)),
            MakeTour(5, new DateTime(2026, 12, 1, 13, 0, 0)),
        };

        Tour[] result = TourSorter.CopyFirst(tours, 2);
        
        Assert.HasCount(2, result);
        Assert.AreSame(tours[0], result[0]);
        Assert.AreSame(tours[1], result[1]);
    }
    
    // SR10: ComesBefore orders by StartTime, then by lower TourId
    [TestMethod]
    [DataRow(1, 9, 2, 10, true)]
    [DataRow(1, 10, 2, 9, false)]
    [DataRow(3, 10, 7, 10, true)]
    [DataRow(7, 10, 3, 10, false)]
    [DataRow(5, 10, 5, 10, true)]
    public void ComesBefore_TimeThenTourId_ReturnsExpected(int xId, int xHour, int yId, int yHour, bool expected)
    {
        Tour x = MakeTour(xId, new DateTime(2026, 12, 1, xHour, 0, 0));
        Tour y = MakeTour(yId, new DateTime(2026, 12, 1, yHour, 0, 0));
        
        Assert.AreEqual(expected, TourSorter.ComesBefore(x, y));
    }
    
    // SR11: MergeSort refuses a null array
    [TestMethod]
    public void MergeSort_NullArray_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => TourSorter.MergeSort(null!, 0, 2));
    }
    
    // SR12: CopyFirst refuses a count below 0 or above the array length
    [TestMethod]
    [DataRow(-1)]
    [DataRow(6)]
    public void CopyFirst_CountOutOfRange_ThrowsArgumentOutOfRangeException(int count)
    {
        Tour[] tours =
        {
            MakeTour(1, new DateTime(2026, 12, 1, 9, 0, 0)),
            MakeTour(2, new DateTime(2026, 12, 1, 10, 0, 0)),
            MakeTour(3, new DateTime(2026, 12, 1, 11, 0, 0)),
            MakeTour(4, new DateTime(2026, 12, 1, 12, 0, 0)),
            MakeTour(5, new DateTime(2026, 12, 1, 13, 0, 0)),
        };
        
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TourSorter.CopyFirst(tours, count));
    }
}