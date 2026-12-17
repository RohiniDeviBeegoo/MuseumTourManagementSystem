using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using MuseumTourManagement.Core.Interfaces;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Data
{
    // BookingData talks to the database for TourManager using the stored procedures.
    // It follows IBookingData, so TourManager never needs to know about SQL.
    // Calls stored procedures with typed parameters to prevent SQL injection (Microsoft, no date b; Microsoft, no date c; Microsoft, no date g)
    public class BookingData : IBookingData
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

        // Empty or missing text is saved as NULL in the database (and read back as "")
        private static object TextOrNull(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return DBNull.Value;
            }
            return value;
        }

        // 1. CancelBooking marks a booking as Cancelled and gives its places back to the tour (called by TourManager.CancelBooking)
        public void CancelBooking(int bookingId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("CancelBooking", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                command.ExecuteNonQuery();
            }
        }

        // 2. SaveBooking saves a new booking, adds its places to the tour's BookedCount and returns the new BookingId (called by TourManager.AddBooking)
        public int SaveBooking(Booking booking)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SaveBooking", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@TourId", SqlDbType.Int).Value = booking.TourId;
                command.Parameters.Add("@VisitorName", SqlDbType.VarChar, 100).Value = booking.VisitorName;
                command.Parameters.Add("@VisitorEmail", SqlDbType.VarChar, 100).Value = TextOrNull(booking.VisitorEmail);
                command.Parameters.Add("@Adults", SqlDbType.Int).Value = booking.Adults;
                command.Parameters.Add("@Children", SqlDbType.Int).Value = booking.Children;
                command.Parameters.Add("@Students", SqlDbType.Int).Value = booking.Students;
                command.Parameters.Add("@Seniors", SqlDbType.Int).Value = booking.Seniors;

                SqlParameter totalPrice = command.Parameters.Add("@TotalPrice", SqlDbType.Decimal);
                totalPrice.Precision = 9; // DECIMAL(9,2) = 9 digits in total
                totalPrice.Scale = 2;     // 2 of them after the decimal point
                totalPrice.Value = booking.TotalPrice;

                command.Parameters.Add("@BookedAt", SqlDbType.DateTime).Value = booking.BookedAt;
                command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = booking.Status;

                return (int)command.ExecuteScalar();
            }
        }

        // 3. GetBooking returns one booking by its ID, or null if it does not exist (called by TourManager.CancelBooking)
        public Booking? GetBooking(int bookingId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("GetBooking", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;

                using(SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Booking
                        {
                            BookingId = (int)reader["BookingId"],
                            TourId = (int)reader["TourId"],
                            VisitorName = (string)reader["VisitorName"],
                            VisitorEmail = reader["VisitorEmail"] as string ?? "", // text or empty string
                            Adults = reader["Adults"] as int? ?? 0, // gives number or null, if null 0 is assigned
                            Children = reader["Children"] as int? ?? 0,
                            Students = reader["Students"] as int? ?? 0,
                            Seniors = reader["Seniors"] as int? ?? 0,
                            TotalPrice = reader["TotalPrice"] as decimal? ?? 0m, // a price or 0, m is the decimal number
                            BookedAt = reader["BookedAt"] as DateTime? ?? DateTime.MinValue, // a date or DateTime.MinValue (1 Jan 0001) if none was recorded
                            Status = reader["Status"] as string ?? ""
                        };
                    }
                }
            }
            return null; // no row, the booking does not exist
        }

    }
}