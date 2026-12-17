using Microsoft.Data.SqlClient;
using MuseumTourManagement.Core.Interfaces;
using MuseumTourManagement.Core.Models;
using System;
using System.Configuration;
using System.Data;

namespace MuseumTourManagement.Data
{
    // TourData talks to the database for TourManager using the stored procedures.
    // It follows ITourData, so TourManager never needs to know about SQL.
    // Calls stored procedures with typed parameters to prevent SQL injection (Microsoft, no date b; Microsoft, no date c; Microsoft, no date g)
    public class TourData : ITourData
    {
        // Reading the connection string once from App.config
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

        // 1. CancelTour sets a tour's status to be Cancelled (called by TourManager.CancelTour)
        public void CancelTour(int tourId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("CancelTour", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TourId", SqlDbType.Int).Value = tourId;
                command.ExecuteNonQuery();
            }
        }

        // 2. GuideExists checks whether a guide exists before a tour is saved (called by TourManager)
        public bool GuideExists(int guideId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("GuideExists", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@GuideId", SqlDbType.Int).Value = guideId;
                return (int)command.ExecuteScalar() == 1;
            }

        }

        // 3. SaveTour adds a new tour and returns the new TourId (called by TourManager.AddTour)
        public int SaveTour(Tour tour)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SaveTour", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@Title", SqlDbType.VarChar, 100).Value = tour.Title;
                command.Parameters.Add("@Theme", SqlDbType.VarChar, 50).Value = TextOrNull(tour.Theme);
                command.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = tour.StartTime;
                command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value = tour.DurationMinutes;
                command.Parameters.Add("@Language", SqlDbType.VarChar, 30).Value = TextOrNull(tour.Language);
                command.Parameters.Add("@StepFree", SqlDbType.Bit).Value = tour.StepFree;
                command.Parameters.Add("@Capacity", SqlDbType.Int).Value = tour.Capacity;
                command.Parameters.Add("@BookedCount", SqlDbType.Int).Value = tour.BookedCount;

                SqlParameter price = command.Parameters.Add("@Price", SqlDbType.Decimal);
                price.Precision = 6; // DECIMAL(6,2) = 6 digits in total
                price.Scale = 2;     // 2 of them after the decimal point
                price.Value = tour.Price;

                command.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = tour.Status;
                command.Parameters.Add("@GuideId", SqlDbType.Int).Value = tour.GuideId;

                return (int)command.ExecuteScalar();
            }
        }

        // 4. UpdateTour updates a tour's details (called by TourManager.UpdateTour)
        public void UpdateTour(Tour tour)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("UpdateTour", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@TourId", SqlDbType.Int).Value = tour.TourId;
                command.Parameters.Add("@Title", SqlDbType.VarChar, 100).Value = tour.Title;
                command.Parameters.Add("@Theme", SqlDbType.VarChar, 50).Value = TextOrNull(tour.Theme);
                command.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = tour.StartTime;
                command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value = tour.DurationMinutes;
                command.Parameters.Add("@Language", SqlDbType.VarChar, 30).Value = TextOrNull(tour.Language);
                command.Parameters.Add("@StepFree", SqlDbType.Bit).Value = tour.StepFree;
                command.Parameters.Add("@Capacity", SqlDbType.Int).Value = tour.Capacity;

                SqlParameter price = command.Parameters.Add("@Price", SqlDbType.Decimal);
                price.Precision = 6; // DECIMAL(6,2) = 6 digits in total
                price.Scale = 2;     // 2 of them after the decimal point
                price.Value = tour.Price;

                command.Parameters.Add("@GuideId", SqlDbType.Int).Value = tour.GuideId;

                command.ExecuteNonQuery();
            }
        }

        // 5. DeleteTour deletes a specific tour (called by TourManager.RemoveTour)
        public void DeleteTour(int tourId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("DeleteTour", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TourId", SqlDbType.Int).Value = tourId;

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new InvalidOperationException("This tour still has bookings or stops");
                }
            }
        }

        // 6. GetTours reads every tour from the database (called by TourManager.LoadTours)
        // It uses a plain array that doubles when full, then trims to the exact size.
        public Tour[] GetTours()
        {
            Tour[] tours = new Tour[8]; // starts with 8 spots
            int count = 0; // how many spots are filled

            using(SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("GetTours", connection);
                command.CommandType = CommandType.StoredProcedure;

                using(SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read()) // one loop per row
                    {
                        // Turn this row into a Tour object
                        Tour tour = new Tour
                        {
                            TourId = (int)reader["TourId"],
                            Title = (string)reader["Title"],
                            Theme = reader["Theme"] as string ?? "",
                            StartTime = (DateTime)reader["StartTime"],
                            DurationMinutes = reader["DurationMinutes"] as int? ?? 0,
                            Language = reader["Language"] as string ?? "",
                            StepFree = reader["StepFree"] as bool? ?? false,
                            Capacity = reader["Capacity"] as int? ?? 0,
                            BookedCount = reader["BookedCount"] as int? ?? 0,
                            Price = reader["Price"] as decimal? ?? 0m,
                            Status = reader["Status"] as string ?? "",
                            GuideId = (int)reader["GuideId"]
                        };

                        // If array is full, its size is doubled and the tours are copied across
                        if (count == tours.Length)
                        {
                            Tour[] bigger = new Tour[tours.Length * 2];
                            for(int i = 0; i < count; i++)
                            {
                                bigger[i] = tours[i];
                            }
                            tours = bigger;
                        }

                        tours[count] = tour;
                        count++;
                    }

                }
            }

            // Trim the array to the exact number of tours
            Tour[] result = new Tour[count];
            for(int i = 0; i < count; i++)
            {
                result[i] = tours[i];
            }
            return result;
        }

    }

}