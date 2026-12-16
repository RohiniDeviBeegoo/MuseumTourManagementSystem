using MuseumTourManagement.Core.Interfaces;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Tests.Fakes;

// Fake data class in place of the database, so the tests are fast and repeatable (Microsoft, 2025b)
public class FakeTourData : ITourData
{
    // The stored tours in the fake, using an array
    private Tour[] _tours = new Tour[100];
    
    // How many slots in _tours are used
    private int _count = 0;
    
    // The ID SaveTour gives to the next new tour
    private int _nextId = 1;
    
    // Tour IDs that DeleteTour must refuse
    public int[] ToursWithBookings = [];
    
    // How many times each method was called, so a test can check if the database was or wasn't used
    public int SaveCalls, UpdateCalls, CancelCalls, DeleteCalls;
    
    // Puts a tour in the fake before a test starts
    public void Seed(Tour tour)
    {
        _tours[_count] = tour;
        _count++;
    }

    // Returns a copy of every stored tour
    public Tour[] GetTours()
    {
        Tour[] result = new Tour[_count];
        for (int i = 0; i < _count; i++)
        {
            result[i] = _tours[i];
        }

        return result;
    }
    
    // Guides 1 to 5 exist, any other ID does not
    public bool GuideExists(int guideId)
    {
        return guideId >= 1 && guideId <= 5;
    }
    
    // Stores a new tour and returns the next ID
    public int SaveTour(Tour tour)
    {
        SaveCalls++;
        int id = _nextId;
        _nextId++;
        _tours[_count] = tour;
        _count++;
        return id;
    }
    
    // Returns the slot of the tour with this ID, or -1 if it is not stored
    private int FindIndex(int tourId)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_tours[i].TourId == tourId)
            {
                return i;
            }
        }
        
        return -1;
    }
    
    // Replaces the tour with the same ID
    public void UpdateTour(Tour tour)
    {
        UpdateCalls++;
        int index = FindIndex(tour.TourId);
        if (index != -1)
        {
            _tours[index] = tour;
        }
    }
    
    // Sets the tour's Status to Cancelled
    public void CancelTour(int tourId)
    {
        CancelCalls++;
        int index = FindIndex(tourId);
        if (index != -1)
        {
            _tours[index].Status = "Cancelled";
        }
    }
    
    // Refuses tours in ToursWithBookings, otherwise removes the tour
    public void DeleteTour(int tourId)
    {
        DeleteCalls++;
        for (int i = 0; i < ToursWithBookings.Length; i++)
        {
            if (ToursWithBookings[i] == tourId)
            {
                throw new InvalidOperationException("This tour still has bookings or stops");
            }
        }

        int index = FindIndex(tourId);
        if (index == -1)
        {
            return;
        }

        for (int i = index; i < _count - 1; i++)
        {
            _tours[i] = _tours[i + 1];
        }

        _count--;
    }
}