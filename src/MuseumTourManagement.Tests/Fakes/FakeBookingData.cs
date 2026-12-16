using MuseumTourManagement.Core.Interfaces;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Tests.Fakes;

// Fake data class in place of the database, so the tests are fast and repeatable (Microsoft, 2025b)
public class FakeBookingData : IBookingData
{
    // Bookings stored in the fake, using an array
    private Booking[] _bookings = new Booking[100];
    
    // How many slots in _bookings are used
    private int _count = 0;
    
    // The ID SaveBooking gives to the next new booking
    private int _nextId = 1;
    
    // How many times SaveBooking was called
    public int SaveCalls;

    // How many times CancelBooking was called
    public int CancelCalls;
    
    // Puts a booking in the fake before a test starts
    public void Seed(Booking booking)
    {
        _bookings[_count] = booking;
        _count++;
    }
    
    // Returns the booking with this ID, or null if it is not stored
    public Booking? GetBooking(int bookingId)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_bookings[i].BookingId == bookingId)
            {
                return _bookings[i];
            }
        }
        
        return null;
    }
    
    // Stores a new booking and returns the next ID
    public int SaveBooking(Booking booking)
    {
        SaveCalls++;
        int id = _nextId;
        _nextId++;
        _bookings[_count] = booking;
        _count++;
        return id;
    }
    
    // Sets the booking's Status to Cancelled
    public void CancelBooking(int bookingId)
    {
        CancelCalls++;
        Booking? booking = GetBooking(bookingId);
        if (booking != null)
        {
            booking.Status = "Cancelled";
        }
    }
}