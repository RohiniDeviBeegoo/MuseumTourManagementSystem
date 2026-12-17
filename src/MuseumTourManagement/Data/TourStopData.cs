using Microsoft.Data.SqlClient;
using MuseumTourManagement.Core.Models;
using System;
using System.Configuration;
using System.Data;
using System.Collections.Generic;

namespace MuseumTourManagement.Data
{
    // TourStopData talks to the database for the tour route (which exhibits a tour visits), using the TourStop stored procedures
    // Calls stored procedures with typed parameters to prevent SQL injection (Microsoft, no date b; Microsoft, no date c; Microsoft, no date g)
    public class TourStopData
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

        // GetTourStops is used by ToursForm to show a tour's route; SaveTourStop and DeleteTourStop are ready for editing routes later

        // 1. DeleteTourStop removes one stop, chosen by its TourId and ExhibitId
        public void DeleteTourStop(int tourId, int exhibitId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("DeleteTourStop", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TourId", SqlDbType.Int).Value = tourId;
                command.Parameters.Add("@ExhibitId", SqlDbType.Int).Value = exhibitId;
                int rows = command.ExecuteNonQuery();
                if (rows == 0)
                {
                    throw new KeyNotFoundException("This exhibit is not a stop on this tour");
                }

            }
        }


        // 2. SaveTourStop adds an exhibit as a stop on a tour, a duplicate pair (2627) or an unknown tour or exhibit (547) becomes a clear message
        public void SaveTourStop(TourStop stop)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SaveTourStop", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TourId", SqlDbType.Int).Value = stop.TourId;
                command.Parameters.Add("@ExhibitId", SqlDbType.Int).Value = stop.ExhibitId;
                command.Parameters.Add("@StopOrder", SqlDbType.Int).Value = stop.StopOrder;

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new InvalidOperationException("This tour or exhibit does not exist");
                }
                catch (SqlException ex) when (ex.Number == 2627)
                {
                    throw new InvalidOperationException("This exhibit is already a stop on this tour");
                }

            }


        }


        // 3. GetTourStops reads the stops of one tour, in route order, into a TourStop[] that grows when full
        public TourStop[] GetTourStops(int tourId)
        {
            TourStop[] stops = new TourStop[8]; // starts with 8 spots
            int count = 0; // how many spots are filled

            using(SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("GetTourStops", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TourId", SqlDbType.Int).Value = tourId;

                using(SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read()) // one loop per row
                    {
                        // Turn this row into a TourStop object
                        TourStop stop = new TourStop
                        {
                            TourId = (int)reader["TourId"],
                            ExhibitId = (int)reader["ExhibitId"],
                            StopOrder = reader["StopOrder"] as int? ?? 0
                        };

                        // If the array is full, its size is doubled and the stops are copied across
                        if(count == stops.Length)
                        {
                            TourStop[] bigger = new TourStop[stops.Length * 2];
                            for (int i = 0; i < count; i++)
                            {
                                bigger[i] = stops[i];
                            }
                            stops = bigger;
                        }
                        stops[count] = stop;
                        count++;
                    }
                }
            }

            // Trim the array to the exact number of stops
            TourStop[] result = new TourStop[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = stops[i];
            }
            return result;
        }


    }
}
