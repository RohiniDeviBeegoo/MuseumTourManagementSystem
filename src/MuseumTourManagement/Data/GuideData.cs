using Microsoft.Data.SqlClient;
using MuseumTourManagement.Core.Models;
using System;
using System.Configuration;
using System.Data;
using System.Collections.Generic;

namespace MuseumTourManagement.Data
{
    // GuideData talks to the database for the Admin form, using the Guide stored procedures.
    // Calls stored procedures with typed parameters to prevent SQL injection (Microsoft, no date b; Microsoft, no date c; Microsoft, no date g)
    public class GuideData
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

        // 1. DeleteGuide removes a guide, if the guide still leads a tour, error 547 becomes a clear message
        public void DeleteGuide(int guideId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("DeleteGuide", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@GuideId", SqlDbType.Int).Value = guideId;

                try
                {
                    int rows = command.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        throw new KeyNotFoundException("No guide with this ID");
                    }
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new InvalidOperationException("This guide still leads a tour");
                }
            }
        }

        // 2. UpdateGuide changes a guide's name, languages and phone, chosen by its GuideId
        public void UpdateGuide(Guide guide)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("UpdateGuide", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@GuideId", SqlDbType.Int).Value = guide.GuideId;
                command.Parameters.Add("@GuideName", SqlDbType.VarChar, 100).Value = guide.GuideName;
                command.Parameters.Add("@GuideLanguages", SqlDbType.VarChar, 100).Value = TextOrNull(guide.GuideLanguages);
                command.Parameters.Add("@Phone", SqlDbType.VarChar, 30).Value = TextOrNull(guide.Phone);

                int rows = command.ExecuteNonQuery();
                if (rows == 0)
                {
                    throw new KeyNotFoundException("No guide with this ID");
                }
                
            }
        }

        // 3. SaveGuide adds a new guide and returns the new GuideId that SQL Server created
        public int SaveGuide(Guide guide)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SaveGuide", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@GuideName", SqlDbType.VarChar, 100).Value = guide.GuideName;
                command.Parameters.Add("@GuideLanguages", SqlDbType.VarChar, 100).Value = TextOrNull(guide.GuideLanguages);
                command.Parameters.Add("@Phone", SqlDbType.VarChar, 30).Value = TextOrNull(guide.Phone);
                return (int)command.ExecuteScalar();
            }
        }

        // 4. GetGuides reads every guide from the database into a Guide[] that grows when full
        public Guide[] GetGuides()
        {
            Guide[] guides = new Guide[8]; // starts with 8 spots
            int count = 0; // how many spots are filled

            using(SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("GetGuides", connection);
                command.CommandType = CommandType.StoredProcedure;

                using(SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read()) // one loop per row
                    {
                        // Turn this row into a Guide object
                        Guide guide = new Guide
                        {
                            GuideId = (int)reader["GuideId"],
                            GuideName = (string)reader["GuideName"],
                            GuideLanguages = reader["GuideLanguages"] as string ?? "",
                            Phone = reader["Phone"] as string ?? ""
                        };
                    

                        // If array is full, its size is doubled and the guides are copied across
                        if (count == guides.Length)
                        {
                            Guide[] bigger = new Guide[guides.Length * 2];
                            for (int i = 0; i < count; i++)
                            {
                                bigger[i] = guides[i];
                            }
                            guides = bigger;
                        }

                        guides[count] = guide;
                        count++;
                    }

                }
            }

            // Trim the array to the exact number of guides
            Guide[] result = new Guide[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = guides[i];
            }
            return result;

        }
    }
}
