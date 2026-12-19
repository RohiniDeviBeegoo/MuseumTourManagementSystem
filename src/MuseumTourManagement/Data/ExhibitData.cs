using Microsoft.Data.SqlClient;
using MuseumTourManagement.Core.Models;
using System;
using System.Configuration;
using System.Data;
using System.Collections.Generic;

namespace MuseumTourManagement.Data
{
    // ExhibitData talks to the database for the Admin form, using the Exhibit stored procedures.
    // Calls stored procedures with typed parameters to prevent SQL injection (Microsoft, no date b; Microsoft, no date c; Microsoft, no date g)
    public class ExhibitData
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

        // All 4 methods are called by the Admin form

        // 1. DeleteExhibit removes an exhibit, if it is still a stop on a tour, error 547 becomes a clear message
        public void DeleteExhibit(int exhibitId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("DeleteExhibit", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ExhibitId", SqlDbType.Int).Value = exhibitId;

                try
                {
                    int rows = command.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        throw new KeyNotFoundException("No exhibit with this ID");
                    }
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new InvalidOperationException("This exhibit is still a stop on a tour");
                }
            }
        }

        // 2. UpdateExhibit changes an exhibit's details, chosen by its ExhibitId
        public void UpdateExhibit(Exhibit exhibit)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("UpdateExhibit", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ExhibitId", SqlDbType.Int).Value = exhibit.ExhibitId;
                command.Parameters.Add("@ExhibitName", SqlDbType.VarChar, 100).Value = exhibit.ExhibitName;
                command.Parameters.Add("@Type", SqlDbType.VarChar, 30).Value = TextOrNull(exhibit.Type);
                command.Parameters.Add("@ArtistOrMaker", SqlDbType.VarChar, 100).Value = TextOrNull(exhibit.ArtistOrMaker);
                command.Parameters.Add("@Period", SqlDbType.VarChar, 50).Value = TextOrNull(exhibit.Period);
                command.Parameters.Add("@Origin", SqlDbType.VarChar, 50).Value = TextOrNull(exhibit.Origin);
                command.Parameters.Add("@Theme", SqlDbType.VarChar, 50).Value = TextOrNull(exhibit.Theme);
                command.Parameters.Add("@Room", SqlDbType.VarChar, 20).Value = TextOrNull(exhibit.Room);
                command.Parameters.Add("@Description", SqlDbType.VarChar, 600).Value = TextOrNull(exhibit.Description);
                command.Parameters.Add("@OnDisplay", SqlDbType.Bit).Value = exhibit.OnDisplay;

                int rows = command.ExecuteNonQuery();
                if (rows == 0)
                {
                    throw new KeyNotFoundException("No exhibit with this ID");
                }
            }
        }

        // 3. SaveExhibit adds a new exhibit and returns the new ExhibitId that SQL Server created
        public int SaveExhibit(Exhibit exhibit)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SaveExhibit", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ExhibitName", SqlDbType.VarChar, 100).Value = exhibit.ExhibitName;
                command.Parameters.Add("@Type", SqlDbType.VarChar, 30).Value = TextOrNull(exhibit.Type);
                command.Parameters.Add("@ArtistOrMaker", SqlDbType.VarChar, 100).Value = TextOrNull(exhibit.ArtistOrMaker);
                command.Parameters.Add("@Period", SqlDbType.VarChar, 50).Value = TextOrNull(exhibit.Period);
                command.Parameters.Add("@Origin", SqlDbType.VarChar, 50).Value = TextOrNull(exhibit.Origin);
                command.Parameters.Add("@Theme", SqlDbType.VarChar, 50).Value = TextOrNull(exhibit.Theme);
                command.Parameters.Add("@Room", SqlDbType.VarChar, 20).Value = TextOrNull(exhibit.Room);
                command.Parameters.Add("@Description", SqlDbType.VarChar, 600).Value = TextOrNull(exhibit.Description);
                command.Parameters.Add("@OnDisplay", SqlDbType.Bit).Value = exhibit.OnDisplay;
                return (int)command.ExecuteScalar();
            }
        }

        // 4. GetExhibits reads every exhibit from the database into an Exhibit[] that grows when full
        public Exhibit[] GetExhibits()
        {
            Exhibit[] exhibits = new Exhibit[8]; // starts with 8 spots
            int count = 0; // how many spots are filled

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("GetExhibits", connection);
                command.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read()) // one loop per row
                    {
                        // Turn this row into an Exhibit object
                        Exhibit exhibit = new Exhibit
                        {
                            ExhibitId = (int)reader["ExhibitId"],
                            ExhibitName = (string)reader["ExhibitName"],
                            Type = reader["Type"] as string ?? "",
                            ArtistOrMaker = reader["ArtistOrMaker"] as string ?? "",
                            Period = reader["Period"] as string ?? "",
                            Origin = reader["Origin"] as string ?? "",
                            Theme = reader["Theme"] as string ?? "",
                            Room = reader["Room"] as string ?? "",
                            Description = reader["Description"] as string ?? "",
                            OnDisplay = reader["OnDisplay"] as bool? ?? false
                        };


                        // If array is full, its size is doubled and the exhibits are copied across
                        if (count == exhibits.Length)
                        {
                            Exhibit[] bigger = new Exhibit[exhibits.Length * 2];
                            for (int i = 0; i < count; i++)
                            {
                                bigger[i] = exhibits[i];
                            }
                            exhibits = bigger;
                        }

                        exhibits[count] = exhibit;
                        count++;
                    }

                }
            }

            // Trim the array to the exact number of exhibits
            Exhibit[] result = new Exhibit[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = exhibits[i];
            }
            return result;

        }
    }
}