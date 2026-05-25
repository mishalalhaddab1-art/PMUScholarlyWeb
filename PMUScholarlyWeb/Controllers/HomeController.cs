using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PMUScholarlyWeb.Models;
using System;

namespace PMUScholarlyWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            return View();
        }

        // NEW: Handles clicks from the search page to load specific scholar data
        public IActionResult Profile(int id)
        {
            var profile = new ScholarProfileViewModel();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // 1. Get Scholar Details
                    string scholarSql = @"SELECT S.Scholar_ID, S.FirstName, S.LastName, S.Email, S.H_Index, S.Citations, P.Program_Name 
                                          FROM Scholars S LEFT JOIN Programs P ON S.Program_ID = P.Program_ID WHERE S.Scholar_ID = @id";
                    using (SqlCommand cmd = new SqlCommand(scholarSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                profile.ScholarId = Convert.ToInt32(reader["Scholar_ID"]);
                                profile.FullName = $"{reader["FirstName"]} {reader["LastName"]}";
                                profile.Email = reader["Email"] == DBNull.Value ? "N/A" : reader["Email"].ToString();
                                profile.Department = reader["Program_Name"] == DBNull.Value ? "Unknown" : reader["Program_Name"].ToString();
                                profile.HIndex = reader["H_Index"] == DBNull.Value ? 0 : Convert.ToInt32(reader["H_Index"]);
                                profile.Citations = reader["Citations"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Citations"]);
                            }
                            else { return NotFound("Scholar not found in database."); }
                        }
                    }

                    // 2. Get their specific Publications
                    string pubSql = @"SELECT P.Title, P.Publish_Year, J.Journal_Title, P.DOI 
                                      FROM Scholar_Publications SP 
                                      JOIN Publications P ON SP.IC_ID = P.IC_ID 
                                      LEFT JOIN Journals J ON P.Journal_ID = J.Journal_ID 
                                      WHERE SP.Scholar_ID = @id ORDER BY P.Publish_Year DESC";
                    using (SqlCommand cmd = new SqlCommand(pubSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                profile.Publications.Add(new PublicationModel
                                {
                                    Title = reader["Title"].ToString(),
                                    Year = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]),
                                    JournalName = reader["Journal_Title"] == DBNull.Value ? "Unknown Journal" : reader["Journal_Title"].ToString(),
                                    DOI = reader["DOI"].ToString()
                                });
                            }
                        }
                    }
                }
                return View(profile);
            }
            catch (Exception ex)
            {
                return Content("Database connection error: " + ex.Message);
            }
        }
    }
}